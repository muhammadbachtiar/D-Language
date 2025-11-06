using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Admin.Queries
{
    public record GetTopUsersByRevenueQuery : IRequest<List<UserTopDto>>
    {
        public int Limit { get; set; } = 3;
    }
}