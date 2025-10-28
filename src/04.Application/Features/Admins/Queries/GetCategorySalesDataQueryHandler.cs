using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Application.Features.Admin.Queries;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Admin.Handlers
{
    public class GetCategorySalesDataQueryHandler : IRequestHandler<GetCategorySalesDataQuery, List<CategorySalesDataDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetCategorySalesDataQueryHandler> _logger;

        public GetCategorySalesDataQueryHandler(
            IUnitOfWork unitOfWork, 
            ILogger<GetCategorySalesDataQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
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
                throw new ExternalServiceException(
                    "An error occurred while fetching category sales data from the database.", 
                    ex, 
                    new { request.Year }
                );
            }
        }
    }
}