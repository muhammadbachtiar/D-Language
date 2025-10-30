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
            ArgumentNullException.ThrowIfNull(myCourse);

            await EnsureExistsAsync(() => _unitOfWork.MyCourses.UserExistsAsync(request.MyCourseDto.UserId),
                "User", request.MyCourseDto.UserId);

            await EnsureExistsAsync(() => _unitOfWork.MyCourses.CourseExistsAsync(request.MyCourseDto.CourseId),
                "Course", request.MyCourseDto.CourseId);

            await EnsureExistsAsync(() => _unitOfWork.MyCourses.ScheduleExistsAsync(request.MyCourseDto.ScheduleId),
                "Schedule", request.MyCourseDto.ScheduleId);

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
        
        private void LogAndThrowNotFound(string entityName, object id)
        {
            _logger.LogWarning("{Entity} not found: {Id}", entityName, id);
            throw new NotFoundException($"{entityName} does not exist.");
        }

        private async Task EnsureExistsAsync(Func<Task<bool>> existsFunc, string entityName, object id)
        {
            if (!await existsFunc())
            {
                LogAndThrowNotFound(entityName, id);
            }
        }
    }
}