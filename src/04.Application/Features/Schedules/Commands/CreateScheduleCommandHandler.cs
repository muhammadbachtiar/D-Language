using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Schedules.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Schedules.Handlers
{
    public class CreateScheduleCommandHandler : IRequestHandler<CreateScheduleCommand, ScheduleDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateScheduleCommandHandler> _logger;

        public CreateScheduleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateScheduleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ScheduleDto> Handle(CreateScheduleCommand request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.CreateScheduleDto.CourseId);
            if (course == null)
            {
                _logger.LogWarning("Attempt to create schedule with non-existent CourseId: {CourseId}", request.CreateScheduleDto.CourseId);
                throw new NotFoundException("Course does not exist.");
            }


            if (await _unitOfWork.Schedules.ExistsWithCourseAndScheduleAtAsync(request.CreateScheduleDto.CourseId, request.CreateScheduleDto.ScheduleAt))
            {
                _logger.LogWarning("Duplicate schedule detected for CourseId: {CourseId} at {ScheduleAt}", request.CreateScheduleDto.CourseId, request.CreateScheduleDto.ScheduleAt);
                throw new BusinessLogicException("Schedule with the same CourseId and ScheduleAt already exists.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var schedule = _mapper.Map<Schedule>(request.CreateScheduleDto);
                schedule.ScheduleAt = request.CreateScheduleDto.ScheduleAt;
                schedule.CreatedAt = DateTimeOffset.UtcNow;
                schedule.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Schedules.CreateAsync(schedule);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Reload with Course for logging and mapping
                var createdSchedule = await _unitOfWork.Schedules.GetByIdAsync(schedule.Id);

                _logger.LogInformation("Schedule created for Course: {CourseTitle} with ID: {ScheduleId} at {ScheduleAt}", createdSchedule?.Course?.Title, schedule.Id, schedule.ScheduleAt);
                return _mapper.Map<ScheduleDto>(createdSchedule);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating schedule for CourseId: {CourseId}", request.CreateScheduleDto.CourseId);
                throw new ExternalServiceException(
                    "An error occurred while creating the schedule.",
                    ex,
                    new { request.CreateScheduleDto.CourseId, request.CreateScheduleDto.ScheduleAt }
                );
            }
        }
    }
}