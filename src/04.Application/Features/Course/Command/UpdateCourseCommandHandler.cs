using AutoMapper;
using MediatR;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Courses.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Courses.Handlers
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseDto?>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCourseCommandHandler> _logger;

        public UpdateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CourseDto?> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var course = await _unitOfWork.Courses.GetCourseByIdAsync(request.Id);
                if (course == null)
                {
                    _logger.LogWarning("Course not found for updating: ID {CourseId}", request.Id);
                    throw new NotFoundException("Course not found.", new { request.Id });
                }

                _mapper.Map(request.CourseDto, course);
                course.UpdatedAt = DateTimeOffset.UtcNow;

                // Validasi untu CategoryId
                if (course.CategoryId == 0)
                {
                    throw new ArgumentException("CategoryId tidak boleh bernilai 0.");
                }
                // Validasi: CategoryId harus ada di database
                var categoryExists = await _unitOfWork.Categories.ExistsAsync(course.CategoryId);
                if (!categoryExists)
                {
                    throw new ArgumentException($"Category dengan ID {course.CategoryId} tidak ditemukan.");
                }

                await _unitOfWork.Courses.UpdateAsync(course);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Course updated with ID: {CourseId}", course.Id);

                return _mapper.Map<CourseDto>(course);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error updating course with ID: {CourseId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while updating the course.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}