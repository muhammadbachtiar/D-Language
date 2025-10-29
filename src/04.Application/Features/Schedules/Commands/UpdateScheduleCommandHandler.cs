using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Schedules.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Schedules.Handlers
{
    public class UpdateScheduleCommandHandler : IRequestHandler<UpdateScheduleCommand, ScheduleDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateScheduleCommandHandler> _logger;

        public UpdateScheduleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateScheduleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ScheduleDto?> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
        {
            var schedule = await _unitOfWork.Schedules.GetByIdAsync(request.Id);
            if (schedule == null)
            {
                _logger.LogWarning("Schedule with ID {ScheduleId} not found for update", request.Id);
                throw new NotFoundException("Schedule does not exist.");
            }

            if (request.UpdateScheduleDto.ScheduleAt != schedule.ScheduleAt || request.UpdateScheduleDto.CourseId != schedule.CourseId)
            {
                var courseId = request.UpdateScheduleDto.CourseId;
                if (await _unitOfWork.Schedules.ExistsWithCourseAndScheduleAtAsync(courseId, request.UpdateScheduleDto.ScheduleAt))
                {
                    _logger.LogWarning("Duplicate schedule detected for CourseId: {CourseId} at {ScheduleAt} during update", courseId, request.UpdateScheduleDto.ScheduleAt);
                    throw new BusinessLogicException("Schedule with the same CourseId and ScheduleAt already exists.");
                }
            }

            var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.UpdateScheduleDto.CourseId);
            if (course == null)
            {
                _logger.LogWarning("Attempt to create schedule with non-existent CourseId: {CourseId}", request.UpdateScheduleDto.CourseId);
                throw new BusinessLogicException("Course does not exist.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.UpdateScheduleDto, schedule);
                schedule.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.Schedules.UpdateAsync(schedule);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Reload with Course for logging
                var updatedSchedule = await _unitOfWork.Schedules.GetByIdAsync(schedule.Id);

                _logger.LogInformation("Schedule updated for Course: {CourseTitle} with ID: {ScheduleId} at {ScheduleAt}", updatedSchedule?.Course?.Title, schedule.Id, schedule.ScheduleAt);
                return _mapper.Map<ScheduleDto>(updatedSchedule);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating schedule with ID: {ScheduleId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while updating the schedule.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}