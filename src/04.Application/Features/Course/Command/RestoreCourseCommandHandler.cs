using MediatR;
using MyApp.Application.Features.Courses.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Courses.Handlers
{
    public class RestoreCourseCommandHandler : IRequestHandler<RestoreCourseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreCourseCommandHandler> _logger;

        public RestoreCourseCommandHandler(IUnitOfWork unitOfWork, ILogger<RestoreCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(RestoreCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.Id);
                if (course == null)
                {
                    _logger.LogWarning("Course not found for restoration: ID {CourseId}", request.Id);
                    throw new NotFoundException("Course not found.", new { request.Id });
                }

                if (course.IsActive)
                {
                    throw new BusinessLogicException("Cannot restore an already active course");
                }

                // restore: change IsActive to true
                course.IsActive = true;
                course.UpdatedAt = DateTimeOffset.UtcNow;
                await _unitOfWork.Courses.UpdateAsync(course);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Course restored with ID: {CourseId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error restoring course with ID: {CourseId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while restoring the course.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}