using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Exceptions;
using MyApp.WebAPI.Features.MyCourses.Queries;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.MyCourses.Handlers
{
    public class GetMyCourseByIdQueryHandler : IRequestHandler<GetMyCourseByIdQuery, MyCourseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetMyCourseByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MyCourseDto?> Handle(GetMyCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var myCourse = await _unitOfWork.MyCourses.GetByIdWithDetailsAsync(request.Id);

            if (myCourse == null)
            {
                throw new NotFoundException($"MyCourse dengan ID:{request.Id} tidak ditemukan", new { request.Id });
            }

            return _mapper.Map<MyCourseDto>(myCourse);
        }
    }
}