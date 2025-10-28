using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Categories.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Categories.Handlers
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCategoryCommandHandler> _logger;

        public CreateCategoryCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateCategoryCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            if (await _unitOfWork.Categories.ExistsWithTitleAsync(request.CategoryDto.Title))
            {
                _logger.LogWarning("Attempt to create category with existing name: {Title}", request.CategoryDto.Title);
                throw new BusinessLogicException($"Kategori dengan nama '{request.CategoryDto.Title}' sudah ada.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var category = _mapper.Map<Category>(request.CategoryDto);
                category.CreatedAt = DateTimeOffset.UtcNow;
                category.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Categories.CreateAsync(category);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Category created: {CategoryName} with ID: {CategoryId}", category.Title, category.Id);
                return _mapper.Map<CategoryDto>(category);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating category: {CategoryName}", request.CategoryDto.Title);
                throw new ExternalServiceException(
                    "An error occurred while creating the category.",
                    ex,
                    new { request.CategoryDto.Title }
                );
            }
        }
    }
}