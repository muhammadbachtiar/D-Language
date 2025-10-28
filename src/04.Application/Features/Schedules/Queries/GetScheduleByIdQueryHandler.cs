using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Base.Exceptions;
using MyApp.Application.Features.Schedules.Queries;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Schedules.Handlers
{
    public class GetScheduleByIdQueryHandler : IRequestHandler<GetScheduleByIdQuery, ScheduleDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetScheduleByIdQueryHandler> _logger;

        public GetScheduleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetScheduleByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ScheduleDto?> Handle(GetScheduleByIdQuery request, CancellationToken cancellationToken)
        {
            var schedule = await _unitOfWork.Schedules.GetByIdAsync(request.Id);

            if (schedule == null)
            {
                _logger.LogWarning("Schedule with ID {ScheduleId} not found", request.Id);
                throw new NotFoundException($"Schedule dengan ID: {request.Id} tidak ditemukan", new { request.Id });
            }

            _logger.LogInformation("Retrieved schedule with ID: {ScheduleId}", request.Id);
            return _mapper.Map<ScheduleDto>(schedule);
        }
    }
}