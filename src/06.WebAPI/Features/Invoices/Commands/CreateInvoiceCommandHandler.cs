using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Invoices.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.Invoices.Handlers
{
    public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateInvoiceCommandHandler> _logger;

        public CreateInvoiceCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateInvoiceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var invoice = _mapper.Map<Invoice>(request.InvoiceDto);
                invoice.NumberInvoice = GenerateInvoiceNumber();
                invoice.PaidAt = DateTimeOffset.UtcNow;
                invoice.CreatedAt = DateTimeOffset.UtcNow;
                invoice.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Invoices.CreateAsync(invoice);
                await _unitOfWork.SaveChangesAsync();

                // Add invoice items
                foreach (var itemDto in request.InvoiceDto.Items)
                {
                    var invoiceItem = _mapper.Map<InvoiceItem>(itemDto);
                    invoiceItem.InvoiceId = invoice.Id;
                    invoiceItem.CreatedAt = DateTimeOffset.UtcNow;
                    invoiceItem.UpdatedAt = DateTimeOffset.UtcNow;
                    
                    await _unitOfWork.InvoiceItems.CreateAsync(invoiceItem);
                }

                await _unitOfWork.SaveChangesAsync();
                
                // Load with details
                var createdInvoice = await _unitOfWork.Invoices.GetByIdWithDetailsAsync(invoice.Id);

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Invoice created with Number: {InvoiceNumber} and ID: {InvoiceId}",
                    invoice.NumberInvoice, invoice.Id);

                return _mapper.Map<InvoiceDto>(createdInvoice);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating invoice");
                throw;
            }
        }

        private string GenerateInvoiceNumber()
        {
            var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"DLA-{timestamp}-{random}";
        }
    }
}