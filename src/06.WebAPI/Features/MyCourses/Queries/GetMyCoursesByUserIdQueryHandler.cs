using AutoMapper;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.MyCourses.Queries;
using MyApp.WebAPI.Repositories.Interfaces;

namespace MyApp.WebAPI.Features.MyCourses.Handlers
{
    public class GetMyCoursesByUserIdQueryHandler : IRequestHandler<GetMyCoursesByUserIdQuery, IEnumerable<MyCourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetMyCoursesByUserIdQueryHandler> _logger;

        public GetMyCoursesByUserIdQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetMyCoursesByUserIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<MyCourseDto>> Handle(GetMyCoursesByUserIdQuery request, CancellationToken cancellationToken)
        {
            var myCourses = await _unitOfWork.MyCourses.GetByUserIdAsync(request.UserId);
            
            _logger.LogInformation("Retrieved {Count} courses for User: {UserId}", myCourses.Count(), request.UserId);
            
            return _mapper.Map<IEnumerable<MyCourseDto>>(myCourses);
        }
    }
}