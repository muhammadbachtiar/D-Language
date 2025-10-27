using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Categories.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Categories.Handlers
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCategoryByIdQueryHandler> _logger;

        public GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetCategoryByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(request.Id);

            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} not found", request.Id);
                throw new NotFoundException($"Kategori dengan ID:{request.Id} tidak ditemukan", new { CategoryId = request.Id });
            }

            _logger.LogInformation("Retrieved category with ID: {CategoryId}", request.Id);
            return _mapper.Map<CategoryDto>(category);
        }
    }
}