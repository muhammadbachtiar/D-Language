using MediatR;
using MyApp.Shared.DTOs;

namespace MyApp.Application.Features.Carts.Queries
{
    public record GetCartByIdQuery(int Id) : IRequest<CartDto?>;
}