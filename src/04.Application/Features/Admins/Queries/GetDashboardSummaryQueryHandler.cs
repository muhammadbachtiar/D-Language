using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Application.Features.Admin.Queries;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Admin.Handlers
{
    public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetDashboardSummaryQueryHandler> _logger;

        public GetDashboardSummaryQueryHandler(IUnitOfWork unitOfWork, ILogger<GetDashboardSummaryQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<DashboardDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Starting to fetch dashboard summary");
                var summary = await _unitOfWork.Admins.GetDashboardSummaryAsync();
                _logger.LogInformation("Successfully retrieved dashboard summary: TotalUsers={TotalUsers}, TotalRevenue={TotalRevenue}", summary.TotalUsers, summary.TotalRevenue);
                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch dashboard summary");
                throw new ExternalServiceException(
                    "An error occurred while fetching dashboard summary from the database.",
                    ex,
                    new { request }
                );
            }
        }
    }
}