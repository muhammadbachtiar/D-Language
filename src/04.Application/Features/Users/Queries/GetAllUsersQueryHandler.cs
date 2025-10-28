using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base;
using MyApp.Application.Features.Users.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Users.Handlers
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, PagedResponse<IEnumerable<UserDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllUsersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResponse<IEnumerable<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var (users, totalCount) = await _unitOfWork.Users.GetAllAsync(
                request.Parameters, 
                request.Role, 
                request.SearchTerm);
            
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            
            return PagedResponse<IEnumerable<UserDto>>.Create(
                userDtos, 
                request.Parameters.PageNumber, 
                request.Parameters.PageSize, 
                totalCount
            );
        }
    }
}