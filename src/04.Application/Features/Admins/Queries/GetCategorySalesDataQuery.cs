using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Admin.Queries
{
    public class GetCategorySalesDataQuery : IRequest<List<CategorySalesDataDto>>
    {
        public int Year { get; set; }
    }
}