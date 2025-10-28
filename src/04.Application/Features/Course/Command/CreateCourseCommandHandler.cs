using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.Shared.DTOs;
using MyApp.Application.Features.Courses.Commands;
using MyApp.Domain.Entities;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Courses.Handlers
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCourseCommandHandler> _logger;

        public CreateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        // Metode inilah yang dieksekusi oleh MediatR ketika CreateCartCommand dikirim
        public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Memulai transaksi database
                await _unitOfWork.BeginTransactionAsync();

                // AutoMapper untuk mengubah objek CartDto menjadi Models.Cart
                var course = _mapper.Map<Course>(request.CourseDto);
                course.IsActive = true;
                course.CreatedAt = DateTimeOffset.UtcNow;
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

                // melacak objek cart baru ini sebagai sesuatu yang akan ditambahkan ke database
                await _unitOfWork.Courses.CreateCourseAsync(course);
                // menyimpan ke database
                await _unitOfWork.SaveChangesAsync();

                // Load user relationship
                var createdCourse = await _unitOfWork.Courses.GetCourseByIdAsync(course.Id);

                // mengunci transaksi di database
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Course created with ID: {CourseId}", course.Id);

                return _mapper.Map<CourseDto>(createdCourse);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error creating course for categoryId: {CategoryId}", request.CourseDto.CategoryId);
                
                if (ex is DbUpdateException dbEx && dbEx.InnerException != null)
                {
                    _logger.LogError("Inner exception: {Inner}", dbEx.InnerException.Message);
                }

                throw new ExternalServiceException(
                    "An error occurred while creating the course.",
                    ex,
                    new { request.CourseDto.CategoryId }
                );
            }
        }
    }
}