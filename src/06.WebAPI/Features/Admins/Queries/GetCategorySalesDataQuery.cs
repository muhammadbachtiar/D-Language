using MediatR;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Features.Admin.Queries
{
    public class GetCategorySalesDataQuery : IRequest<List<CategorySalesDataDto>>
    {
        public int Year { get; set; }
    }
}