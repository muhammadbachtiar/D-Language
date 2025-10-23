using MyApp.WebAPI.DTOs;
using MediatR; 

namespace MyApp.WebAPI.Features.Admin.Queries
{
    public record GetDashboardSummaryQuery : IRequest<DashboardDto>;
}