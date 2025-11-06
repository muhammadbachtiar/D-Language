using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Invoices.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;
using System.Security.Cryptography;
using MyApp.Application.Interfaces;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class CheckoutCommandHandler : IRequestHandler<CheckoutCommand, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CheckoutCommandHandler> _logger;
        private readonly IEmailService _emailService; 

        public CheckoutCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CheckoutCommandHandler> logger,
            IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;
        }

        public async Task<InvoiceDto> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Starting checkout process for UserId: {UserId} with {ItemCount} items.",
                request.UserId, request.CartItemIds.Count);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Validasi payment method
                var paymentMethod = await _unitOfWork.PaymentMethods.GetByIdAsync(request.PaymentMethodId);

                if (paymentMethod == null)
                {
                    _logger.LogWarning("Checkout failed. PaymentMethod with ID {PaymentMethodId} not found. UserId: {UserId}",
                        request.PaymentMethodId, request.UserId);
                    throw new BusinessLogicException("Selected payment method is not found.");
                }

                if (!paymentMethod.IsActive)
                {
                    _logger.LogWarning("Checkout failed. PaymentMethod {PaymentMethodName} (ID: {PaymentMethodId}) is no longer active. UserId: {UserId}",
                        paymentMethod.Title, request.PaymentMethodId, request.UserId);
                    throw new BusinessLogicException($"Payment method '{paymentMethod.Title}' is no longer available.");
                }

                // 1. Ambil selected cart items
                var selectedCartItems = await _unitOfWork.CartItems.GetByCartItemIdsAsync(request.CartItemIds, request.UserId);
                var cartItemsList = selectedCartItems.ToList();

                if (cartItemsList.Count == 0)
                {
                    _logger.LogWarning("No valid cart items found for checkout. UserId: {UserId}", request.UserId);
                    throw new BusinessLogicException("No items selected for checkout");
                }

                // 2. Hitung total amount
                decimal totalAmount = cartItemsList.Sum(ci => ci.Course?.Price ?? 0);

                // 3. Buat invoice
                var invoice = new Invoice
                {
                    UserId = request.UserId,
                    PaymentMethodId = request.PaymentMethodId,
                    NumberInvoice = GenerateInvoiceNumber(),
                    TotalAmount = totalAmount,
                    PaidAt = DateTimeOffset.UtcNow,
                    CreatedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                await _unitOfWork.Invoices.CreateAsync(invoice);
                await _unitOfWork.SaveChangesAsync();

                // 4. Buat invoice items
                foreach (var cartItem in cartItemsList)
                {
                    var createInvoiceItemDto = new CreateInvoiceItemDto
                    {
                        CourseId = cartItem.CourseId,
                        ScheduleId = cartItem.ScheduleId
                    };

                    var invoiceItem = _mapper.Map<InvoiceItem>(createInvoiceItemDto);
                    invoiceItem.InvoiceId = invoice.Id;
                    invoiceItem.Price = cartItem.Course?.Price ?? 0;
                    invoiceItem.CreatedAt = DateTimeOffset.UtcNow;
                    invoiceItem.UpdatedAt = DateTimeOffset.UtcNow;

                    await _unitOfWork.InvoiceItems.CreateAsync(invoiceItem);
                }

                await _unitOfWork.SaveChangesAsync();

                // 5. Salin ke MyCourse
                foreach (var cartItem in cartItemsList)
                {
                    // Check jika sudah ada
                    var exists = await _unitOfWork.MyCourses.ExistsForUserAsync(
                        request.UserId, 
                        cartItem.CourseId, 
                        cartItem.ScheduleId);

                    if (!exists)
                    {
                        var createMyCourseDto = new CreateMyCourseDto
                        {
                            UserId = request.UserId,
                            CourseId = cartItem.CourseId,
                            ScheduleId = cartItem.ScheduleId
                        };

                        var myCourse = _mapper.Map<MyCourse>(createMyCourseDto);
                        myCourse.CreatedAt = DateTimeOffset.UtcNow;
                        myCourse.UpdatedAt = DateTimeOffset.UtcNow;

                        await _unitOfWork.MyCourses.CreateAsync(myCourse);
                    }
                    else
                    {
                        _logger.LogWarning("MyCourse already exists (skipped): User {UserId}, Course {CourseId}, Schedule {ScheduleId}",
                            request.UserId, cartItem.CourseId, cartItem.ScheduleId);
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                // 6. Hapus selected cart items
                foreach (var cartItem in cartItemsList)
                {
                    await _unitOfWork.CartItems.DeleteAsync(cartItem);
                }
                await _unitOfWork.SaveChangesAsync();

                // Commit transaction
                await _unitOfWork.CommitTransactionAsync();

                // Load dengan details untuk response
                var createdInvoice = await _unitOfWork.Invoices.GetByIdWithDetailsAsync(invoice.Id);

                _logger.LogInformation(
                    "Checkout completed successfully for UserId {UserId} - Invoice: {InvoiceNumber} (ID: {InvoiceId})",
                     request.UserId, invoice.NumberInvoice, invoice.Id);

                var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
                var userEmail = user?.Email ?? string.Empty;


                try
                {
                    await _emailService.SendEmailAsync(userEmail, createdInvoice.ToString(), "Your Invoice from D-Language");
                    _logger.LogInformation("Invoice email sent successfully to {UserEmail} for Invoice ID {InvoiceId}",
                        userEmail, createdInvoice.Id);
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Failed to send invoice email to {UserEmail} for Invoice ID {InvoiceId}",
                        userEmail, createdInvoice.Id);
                }
                




                return _mapper.Map<InvoiceDto>(createdInvoice);
            }
            catch (Exception ex)
            {
                if (ex is BusinessLogicException)
                {
                    _logger.LogWarning("Checkout business logic failed - UserId: {UserId}, Message: {Message}", request.UserId, ex.Message);
                    throw;
                }
                
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "CHECKOUT ERROR - UserId: {UserId}, Message: {Message}", request.UserId, ex.Message);
                throw new ExternalServiceException(
                    "An error occurred during checkout.",
                    ex,
                    new { request.UserId, request.PaymentMethodId }
                );
            }
        }

        private static string GenerateInvoiceNumber()
        {
            var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");

            var randomBytes = new byte[4]; 
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            // Konversi bytes ke integer positif antara 1000 dan 9999
            int randomInt = Math.Abs(BitConverter.ToInt32(randomBytes, 0));
            var randomSuffix = (randomInt % 9000) + 1000; // Pastikan 4 digit (1000-9999)

            return $"DLA-{timestamp}-{randomSuffix}";
        }
    }
}