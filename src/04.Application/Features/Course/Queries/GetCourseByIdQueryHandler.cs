using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Courses.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.WebAPI.Features.Courses.Handlers
{
    public class GetCoursetByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCoursetByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.Id);

            if (course == null)
            {
                throw new NotFoundException($"Course dengan ID:{request.Id} tidak ditemukan", new { CourseId = request.Id });
            }

            return _mapper.Map<CourseDto>(course);
        }
    }
}