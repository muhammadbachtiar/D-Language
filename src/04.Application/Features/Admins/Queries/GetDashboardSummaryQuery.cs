using MyApp.Shared.DTOs;
using MediatR; 

namespace MyApp.Application.Features.Admin.Queries
{
    public record GetDashboardSummaryQuery : IRequest<DashboardDto>;
}