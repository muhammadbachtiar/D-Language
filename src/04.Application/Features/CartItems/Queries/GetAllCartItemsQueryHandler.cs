using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.CartItems.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.CartItems.Handlers
{
    public class GetAllCartItemsQueryHandler : IRequestHandler<GetAllCartItemsQuery, IEnumerable<CartItemDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllCartItemsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CartItemDto>> Handle(GetAllCartItemsQuery request, CancellationToken cancellationToken)
        {
            var cartItems = await _unitOfWork.CartItems.GetAllAsync();

            if (!cartItems.Any())
            {
                throw new NotFoundException("Keranjang kosong");
            }

            return _mapper.Map<IEnumerable<CartItemDto>>(cartItems);
        }
    }
}