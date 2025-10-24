using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Repositories.Interfaces;
using MyApp.WebAPI.Features.Admin.Queries;

namespace MyApp.WebAPI.Features.Admin.Handlers
{
    public class GetCategorySalesDataQueryHandler : IRequestHandler<GetCategorySalesDataQuery, List<CategorySalesDataDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCategorySalesDataQueryHandler> _logger;

        public GetCategorySalesDataQueryHandler(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            ILogger<GetCategorySalesDataQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<CategorySalesDataDto>> Handle(GetCategorySalesDataQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching category sales data for year {Year}", request.Year);
                
                var salesData = await _unitOfWork.Admins.GetCategorySalesDataAsync(request.Year);
                
                _logger.LogInformation("Successfully retrieved category sales data. Categories count: {Count}", salesData.Count);
                
                return salesData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch category sales data for year {Year}", request.Year);
                throw;
            }
        }
    }
}