using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Carts.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Carts.Handlers
{
    public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, CartDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCartByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CartDto?> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
        {
            var cart = await _unitOfWork.Carts.GetByIdWithDetailsAsync(request.Id);

            if (cart == null)
            {
                throw new NotFoundException($"Keranjang dengan ID:{request.Id} tidak ditemukan", new { CartId = request.Id });
            }

            return _mapper.Map<CartDto>(cart);
        }
    }
}