using MediatR;
using MyApp.WebAPI.Features.Categories.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.Categories.Handlers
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
                throw new InvalidOperationException("Cannot restore an already active category");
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
                throw;
            }
        }
    }
}