using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.MyCourses.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.MyCourses.Handlers
{
    public class UpdateMyCourseCommandHandler : IRequestHandler<UpdateMyCourseCommand, MyCourseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateMyCourseCommandHandler> _logger;

        public UpdateMyCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateMyCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<MyCourseDto?> Handle(UpdateMyCourseCommand request, CancellationToken cancellationToken)
        {
            var myCourse = await _unitOfWork.MyCourses.GetByIdWithDetailsAsync(request.Id);
            if (myCourse == null)
            {
                _logger.LogWarning("MyCourse not found for update: ID {MyCourseId}", request.Id);
                throw new NotFoundException("MyCourse does not exist.");
            }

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

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                _mapper.Map(request.MyCourseDto, myCourse);
                myCourse.UpdatedAt = DateTimeOffset.UtcNow;

                await _unitOfWork.MyCourses.UpdateAsync(myCourse);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MyCourse updated: ID {MyCourseId}", request.Id);

                return _mapper.Map<MyCourseDto>(myCourse);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating MyCourse with ID: {MyCourseId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while updating the MyCourse.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}