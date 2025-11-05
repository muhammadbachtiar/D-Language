using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Categories.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Categories.Handlers
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCategoryCommandHandler> _logger;

        public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto?> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found for update", request.Id);
                return null;
            }

            if (await _unitOfWork.Categories.ExistsWithTitleAsync(request.CategoryDto.Title!, request.Id))
            {
                _logger.LogWarning("Attempt to update category with existing name: {Title}", request.CategoryDto.Title);
                throw new BusinessLogicException($"Kategori dengan nama '{request.CategoryDto.Title}' sudah ada.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.CategoryDto, category);
                category.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Categories.UpdateAsync(category);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Category updated: {CategoryName} with ID: {CategoryId}", category.Title, category.Id);
                return _mapper.Map<CategoryDto>(category);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating category: {CategoryName}", category.Title);
                throw new ExternalServiceException(
                    "An error occurred while updating the category.",
                    ex,
                    new { category.Title }
                );
            }
        }
    }
}