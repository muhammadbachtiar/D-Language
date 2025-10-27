using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Courses.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Courses.Handlers
{
    public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, IEnumerable<CourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllCoursesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _unitOfWork.Courses.GetAllCoursesAsync(request.Filter);

            if (courses == null || !courses.Any())
            {
                throw new NotFoundException("Belum ada item yang ditambahkan");
            }

            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
    }
}