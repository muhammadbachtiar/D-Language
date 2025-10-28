using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Courses.Queries;
using MyApp.Application.Interfaces.Repositories;

namespace MyApp.Application.Features.Courses.Handlers
{

    public class GetCoursesByCategoryIdHandler : IRequestHandler<GetAllByCategoryIdQuery, List<CourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetCoursesByCategoryIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<CourseDto>> Handle(GetAllByCategoryIdQuery request, CancellationToken cancellationToken)
        {
            // return await _courseRepository.GetAllByCategoryIdAsync(request.CategoryId);
            var courses = await _unitOfWork.Courses.GetAllByCategoryIdAsync(request.CategoryId);

            if (courses == null || !courses.Any())
            {
                throw new NotFoundException("Belum ada item yang ditambahkan ke kategori ini");
            }

            return _mapper.Map<List<CourseDto>>(courses);
        }
    }
}