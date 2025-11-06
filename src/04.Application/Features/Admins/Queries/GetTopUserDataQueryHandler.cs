// File: MyApp.Application/Features/Admin/Handlers/GetTopUsersByRevenueQueryHandler.cs
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Interfaces.Repositories;
using MyApp.Application.Features.Admin.Queries;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Admin.Handlers
{
    public class GetTopUsersByRevenueQueryHandler : IRequestHandler<GetTopUsersByRevenueQuery, List<UserTopDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetTopUsersByRevenueQueryHandler> _logger;

        public GetTopUsersByRevenueQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetTopUsersByRevenueQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<UserTopDto>> Handle(GetTopUsersByRevenueQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching top {Limit} users by revenue", request.Limit);

                var topUsers = await _unitOfWork.Admins.GetTopUsersByRevenueAsync(request.Limit);

                // Tambahkan Rank (1, 2, 3, ...)
                for (int i = 0; i < topUsers.Count; i++)
                {
                    topUsers[i].Rank = i + 1;
                }

                _logger.LogInformation("Successfully retrieved top {Count} users by revenue", topUsers.Count);

                return topUsers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch top users by revenue. Limit: {Limit}", request.Limit);
                throw new ExternalServiceException(
                    "An error occurred while fetching top users by revenue from the database.",
                    ex,
                    new { request.Limit }
                );
            }
        }
    }
}