using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.MyCourses.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.MyCourses.Handlers
{
    public class CreateMyCourseCommandHandler : IRequestHandler<CreateMyCourseCommand, MyCourseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateMyCourseCommandHandler> _logger;

        public CreateMyCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateMyCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<MyCourseDto> Handle(CreateMyCourseCommand request, CancellationToken cancellationToken)
        {
            // Validate User exists
            if (!await _unitOfWork.MyCourses.UserExistsAsync(request.MyCourseDto.UserId))
            {
                _logger.LogWarning("User not found: {UserId}", request.MyCourseDto.UserId);
                throw new NotFoundException("User does not exist.");
            }

            // Validate Course exists
            if (!await _unitOfWork.MyCourses.CourseExistsAsync(request.MyCourseDto.CourseId))
            {
                _logger.LogWarning("Course not found: {CourseId}", request.MyCourseDto.CourseId);
                throw new NotFoundException("Course does not exist.");
            }

            // Validate Schedule exists
            if (!await _unitOfWork.MyCourses.ScheduleExistsAsync(request.MyCourseDto.ScheduleId))
            {
                _logger.LogWarning("Schedule not found: {ScheduleId}", request.MyCourseDto.ScheduleId);
                throw new NotFoundException("Schedule does not exist.");
            }

            // Check if already exists
            if (await _unitOfWork.MyCourses.ExistsForUserAsync(
                request.MyCourseDto.UserId,
                request.MyCourseDto.CourseId,
                request.MyCourseDto.ScheduleId))
            {
                _logger.LogWarning("MyCourse already exists for User: {UserId}, Course: {CourseId}, Schedule: {ScheduleId}",
                    request.MyCourseDto.UserId, request.MyCourseDto.CourseId, request.MyCourseDto.ScheduleId);
                throw new BusinessLogicException("You already have this course with this schedule.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var myCourse = _mapper.Map<MyCourse>(request.MyCourseDto);
                myCourse.CreatedAt = DateTimeOffset.UtcNow;
                myCourse.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.MyCourses.CreateAsync(myCourse);
                await _unitOfWork.SaveChangesAsync();

                // Load with details
                var createdMyCourse = await _unitOfWork.MyCourses.GetByIdWithDetailsAsync(myCourse.Id);

                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MyCourse created for User: {UserId}, Course: {CourseId}, Schedule: {ScheduleId}, ID: {MyCourseId}",
                    myCourse.UserId, myCourse.CourseId, myCourse.ScheduleId, myCourse.Id);

                return _mapper.Map<MyCourseDto>(createdMyCourse);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating MyCourse");
                throw new ExternalServiceException(
                    "An error occurred while enrolling the course.",
                    ex,
                    new { request.MyCourseDto.UserId, request.MyCourseDto.CourseId }
                );
            }
        }
    }
}