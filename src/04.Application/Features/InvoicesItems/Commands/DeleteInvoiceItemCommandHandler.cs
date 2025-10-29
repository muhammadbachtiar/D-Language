using MediatR;
using MyApp.Application.Features.InvoiceItems.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.InvoiceItems.Handlers
{
    public class DeleteInvoiceItemCommandHandler : IRequestHandler<DeleteInvoiceItemCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteInvoiceItemCommandHandler> _logger;

        public DeleteInvoiceItemCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteInvoiceItemCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteInvoiceItemCommand request, CancellationToken cancellationToken)
        {
            var invoiceItem = await _unitOfWork.InvoiceItems.GetByIdAsync(request.Id);
            if (invoiceItem == null)
            {
                _logger.LogWarning("Invoice item not found for deletion: ID {InvoiceItemId}", request.Id);
                throw new NotFoundException("Invoice item not found.", new { request.Id });
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.InvoiceItems.DeleteAsync(invoiceItem);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("InvoiceItem deleted with ID: {InvoiceItemId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting invoice item with ID: {InvoiceItemId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the invoice item.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}