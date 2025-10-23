using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.MyCourses.Queries;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.MyCourses.Handlers
{
    public class GetAllMyCoursesQueryHandler : IRequestHandler<GetAllMyCoursesQuery, IEnumerable<MyCourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllMyCoursesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MyCourseDto>> Handle(GetAllMyCoursesQuery request, CancellationToken cancellationToken)
        {
            var myCourses = await _unitOfWork.MyCourses.GetAllAsync();
            return _mapper.Map<IEnumerable<MyCourseDto>>(myCourses);
        }
    }
}