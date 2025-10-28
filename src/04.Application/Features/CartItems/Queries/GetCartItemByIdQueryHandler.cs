using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.CartItems.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.CartItems.Handlers
{
    public class GetCartItemByIdQueryHandler : IRequestHandler<GetCartItemByIdQuery, CartItemDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCartItemByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartItemDto?> Handle(GetCartItemByIdQuery request, CancellationToken cancellationToken)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIdWithDetailsAsync(request.Id);

            if (cartItem == null)
            {
                throw new NotFoundException($"Keranjang item dengan ID:{request.Id} tidak ditemukan", new { CartItemId = request.Id });
            }

            return _mapper.Map<CartItemDto>(cartItem);
        }
    }
}