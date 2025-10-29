using MediatR;
using MyApp.Application.Features.Schedules.Commands;
using MyApp.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using MyApp.Base.Exceptions;

namespace MyApp.Application.Features.Schedules.Handlers
{
    public class DeleteScheduleCommandHandler : IRequestHandler<DeleteScheduleCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteScheduleCommandHandler> _logger;

        public DeleteScheduleCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteScheduleCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteScheduleCommand request, CancellationToken cancellationToken)
        {
            var schedule = await _unitOfWork.Schedules.GetByIdAsync(request.Id);
            if (schedule == null)
            {
                _logger.LogWarning("Schedule with ID {ScheduleId} not found for deletion", request.Id);
                throw new NotFoundException("Schedule does not exist.");
            }

            if (await _unitOfWork.Schedules.HasDependenciesAsync(request.Id))
            {
                _logger.LogWarning("Attempt to delete schedule with ID: {ScheduleId} which has associated InvoiceItems or MyCourses", request.Id);
                throw new BusinessLogicException("Schedule has associated InvoiceItems or MyCourses.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                await _unitOfWork.Schedules.DeleteAsync(schedule);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation("Schedule deleted for Course: {CourseTitle} with ID: {ScheduleId}", schedule.Course?.Title, schedule.Id);
                return true;
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Error deleting schedule with ID: {ScheduleId}", request.Id);
                throw new ExternalServiceException(
                    "An error occurred while deleting the schedule.",
                    ex,
                    new { request.Id }
                );
            }
        }
    }
}