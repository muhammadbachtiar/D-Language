using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Categories.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Categories.Handlers
{
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<CategoryDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllCategoriesQueryHandler> _logger;

        public GetAllCategoriesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllCategoriesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _unitOfWork.Categories.GetAllAsync(request.Filter);

            if (categories == null || !categories.Any())
            {
                _logger.LogWarning("No categories found with filter: {@Filter}", request.Filter);
                throw new NotFoundException("Belum ada kategori yang ditambahkan");
            }

            _logger.LogInformation("Retrieved {Count} categories with filter: {@Filter}", categories.Count(), request.Filter);
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }
    }
}