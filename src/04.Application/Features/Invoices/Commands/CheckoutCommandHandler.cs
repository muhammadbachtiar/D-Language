using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Invoices.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;
using System.Security.Cryptography;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class CheckoutCommandHandler : IRequestHandler<CheckoutCommand, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CheckoutCommandHandler> _logger;

        public CheckoutCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CheckoutCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<InvoiceDto> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Starting checkout for UserId: {UserId}, CartItemIds: {CartItemIds}",
                    request.UserId, string.Join(", ", request.CartItemIds));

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

                _logger.LogInformation("Payment method {PaymentMethodName} validated and active.", paymentMethod.Title);

                // 1. Ambil selected cart items
                var selectedCartItems = await _unitOfWork.CartItems.GetByCartItemIdsAsync(request.CartItemIds, request.UserId);
                var cartItemsList = selectedCartItems.ToList();

                if (!cartItemsList.Any())
                {
                    _logger.LogWarning("No valid cart items found for checkout. UserId: {UserId}", request.UserId);
                    throw new BusinessLogicException("No items selected for checkout");
                }

                _logger.LogInformation("Found {Count} cart items to checkout", cartItemsList.Count);

                // 2. Hitung total amount
                decimal totalAmount = cartItemsList.Sum(ci => ci.Course?.Price ?? 0);
                _logger.LogInformation("Total amount: {TotalAmount}", totalAmount);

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

                _logger.LogInformation("Invoice created: {InvoiceNumber} (ID: {InvoiceId})",
                    invoice.NumberInvoice, invoice.Id);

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
                _logger.LogInformation("Created {Count} invoice items", cartItemsList.Count);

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

                        _logger.LogInformation("MyCourse added: User {UserId}, Course {CourseId}, Schedule {ScheduleId}",
                            request.UserId, cartItem.CourseId, cartItem.ScheduleId);
                    }
                    else
                    {
                        _logger.LogWarning("MyCourse already exists (skipped): User {UserId}, Course {CourseId}, Schedule {ScheduleId}",
                            request.UserId, cartItem.CourseId, cartItem.ScheduleId);
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("All MyCourses saved successfully");

                // 6. Hapus selected cart items
                foreach (var cartItem in cartItemsList)
                {
                    await _unitOfWork.CartItems.DeleteAsync(cartItem);
                }
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Removed {Count} cart items", cartItemsList.Count);

                // Commit transaction
                await _unitOfWork.CommitTransactionAsync();
                _logger.LogInformation("Transaction committed successfully");

                // Load dengan details untuk response
                var createdInvoice = await _unitOfWork.Invoices.GetByIdWithDetailsAsync(invoice.Id);

                _logger.LogInformation("Checkout completed successfully - Invoice: {InvoiceNumber}", invoice.NumberInvoice);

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

        private string GenerateInvoiceNumber()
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