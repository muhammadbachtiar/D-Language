using MediatR;
using MyApp.Application.Features.MyCourses.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.MyCourses.Handlers
{
    public class DeleteMyCourseCommandHandler : IRequestHandler<DeleteMyCourseCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteMyCourseCommandHandler> _logger;

        public DeleteMyCourseCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeleteMyCourseCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteMyCourseCommand request, CancellationToken cancellationToken)
        {
            var myCourse = await _unitOfWork.MyCourses.GetByIdAsync(request.Id);
            if (myCourse == null)
            {
                _logger.LogWarning("MyCourse not found for deletion: ID {MyCourseId}", request.Id);
                throw new NotFoundException("MyCourse does not exist.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.MyCourses.DeleteAsync(myCourse);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("MyCourse deleted with ID: {MyCourseId}", request.Id);

                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting MyCourse with ID: {MyCourseId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the MyCourse.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}