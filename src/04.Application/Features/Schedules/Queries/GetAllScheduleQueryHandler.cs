using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Schedules.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Schedules.Handlers
{
    public class GetAllSchedulesQueryHandler : IRequestHandler<GetAllSchedulesQuery, IEnumerable<ScheduleDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllSchedulesQueryHandler> _logger;

        public GetAllSchedulesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllSchedulesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ScheduleDto>> Handle(GetAllSchedulesQuery request, CancellationToken cancellationToken)
        {
            var schedules = await _unitOfWork.Schedules.GetAllAsync(request.CourseId);

            if (schedules == null || !schedules.Any())
            {
                _logger.LogWarning("No schedules found{0}", request.CourseId.HasValue ? $" for CourseId = {request.CourseId}" : "");
                throw new NotFoundException("Belum ada jadwal yang ditambahkan");
            }

            _logger.LogInformation("Retrieved {Count} schedules{0}", schedules.Count(), request.CourseId.HasValue ? $" for CourseId = {request.CourseId}" : "");
            return _mapper.Map<IEnumerable<ScheduleDto>>(schedules);
        }
    }
}