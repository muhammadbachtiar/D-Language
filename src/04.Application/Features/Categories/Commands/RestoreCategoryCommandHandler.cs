using MediatR;
using MyApp.Application.Features.Categories.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Categories.Handlers
{
    public class RestoreCategoryCommandHandler : IRequestHandler<RestoreCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreCategoryCommandHandler> _logger;

        public RestoreCategoryCommandHandler(IUnitOfWork unitOfWork, ILogger<RestoreCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(RestoreCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for restore", request.Id);
                return false;
            }

            if (category.IsActive)
            {
                _logger.LogWarning("Attempt to restore already active category: {CategoryId}", request.Id);
                throw new BusinessLogicException("Cannot restore an already active category");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                category.IsActive = true;
                category.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Category restored: {CategoryId} - {Title}", category.Id, category.Title);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error restoring category: {CategoryId}", category.Id);
                throw new ExternalServiceException(
                    "An error occurred while restoring the category.",
                    ex,
                    new { category.Id }
                );
            }
        }
    }
}