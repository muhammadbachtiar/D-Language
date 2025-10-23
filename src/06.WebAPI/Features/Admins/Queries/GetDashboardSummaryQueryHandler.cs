using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Repositories.Interfaces;
using MyApp.WebAPI.Features.Admin.Queries;

namespace MyApp.WebAPI.Features.Admin.Handlers
{
    public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetDashboardSummaryQueryHandler> _logger;

        public GetDashboardSummaryQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetDashboardSummaryQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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
                throw;
            }
        }
    }
}