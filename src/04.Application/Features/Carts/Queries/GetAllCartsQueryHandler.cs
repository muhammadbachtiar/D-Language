using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Carts.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Carts.Handlers
{
    public class GetAllCartsQueryHandler : IRequestHandler<GetAllCartsQuery, IEnumerable<CartDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllCartsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CartDto>> Handle(GetAllCartsQuery request, CancellationToken cancellationToken)
        {
            var carts = await _unitOfWork.Carts.GetAllAsync();

            if (!carts.Any())
            {
                throw new NotFoundException("Belum ada item yang ditambahkan");
            }

            return _mapper.Map<IEnumerable<CartDto>>(carts);
        }
    }
}