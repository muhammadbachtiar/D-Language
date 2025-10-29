using MediatR;
using MyApp.Application.Features.Invoices.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Invoices.Handlers
{
    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteInvoiceCommandHandler> _logger;

        public DeleteInvoiceCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteInvoiceCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdWithDetailsAsync(request.Id);
            if (invoice == null)
            {
                _logger.LogWarning("Invoice not found for deletion: ID {InvoiceId}", request.Id);
                throw new NotFoundException("Invoice not found.", new { request.Id });
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Delete invoice items first
                foreach (var item in invoice.Items.ToList())
                {
                    await _unitOfWork.InvoiceItems.DeleteAsync(item);
                }

                // Delete invoice
                await _unitOfWork.Invoices.DeleteAsync(invoice);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Invoice deleted with ID: {InvoiceId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting invoice with ID: {InvoiceId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the invoice.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}