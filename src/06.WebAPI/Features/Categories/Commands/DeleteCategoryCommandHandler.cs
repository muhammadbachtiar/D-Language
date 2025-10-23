using MediatR;
using MyApp.WebAPI.Features.Categories.Commands;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MyApp.WebAPI.Features.Categories.Handlers
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteCategoryCommandHandler> _logger;

        public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for deletion", request.Id);
                return false;
            }

            if (!category.IsActive)
            {
                _logger.LogWarning("Attempt to delete already inactive category: {CategoryId}", request.Id);
                throw new InvalidOperationException("Cannot delete an already inactive category");
            }

            // var hasActiveCourses = await _unitOfWork.Courses
            //     .AnyAsync(c => c.CategoryId == request.Id, cancellationToken);

            // if (hasActiveCourses)
            // {
            //     _logger.LogWarning("Attempt to delete category with active courses: {CategoryId}", request.Id);
            //     throw new InvalidOperationException("Cannot delete category with active courses");
            // }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                category.IsActive = false;
                category.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Category soft deleted: {CategoryId} - {Title}", category.Id, category.Title);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting category: {CategoryId}", category.Id);
                throw;
            }
        }
    }
}