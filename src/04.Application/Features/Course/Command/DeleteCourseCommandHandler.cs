using MediatR;
using MyApp.Application.Features.Courses.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Courses.Handlers
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteCourseCommandHandler> _logger;

        public DeleteCourseCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.Id);
                if (course == null)
                {
                    _logger.LogWarning("Course not found for deletion: ID {CourseId}", request.Id);
                    throw new NotFoundException("Course not found.", new { request.Id });
                }

                if (!course.IsActive)
                {
                    throw new BusinessLogicException("Cannot delete an already inactive course");
                }

                // Soft delete
                course.IsActive = false;
                course.UpdatedAt = DateTimeOffset.UtcNow;
                await _unitOfWork.Courses.UpdateAsync(course);

                // await _unitOfWork.Courses.DeleteAsync(course);  // hard delete
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Course deleted with ID: {CourseId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting course with ID: {CourseId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the course.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}