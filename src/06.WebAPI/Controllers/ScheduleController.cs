using Microsoft.AspNetCore.Mvc;
using MyApp.Shared.DTOs;
using MediatR;
using MyApp.Application.Features.Schedules.Commands;
using MyApp.Application.Features.Schedules.Queries;
using MyApp.Base;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class SchedulesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<SchedulesController> _logger;

        public SchedulesController(IMediator mediator, ILogger<SchedulesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ScheduleDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] int? courseId)
        {
            try
            {
                if (courseId.HasValue)
                {
                    _logger.LogInformation("Fetching schedules for CourseId = {CourseId}", courseId.Value);
                }
                else
                {
                    _logger.LogInformation("Fetching all schedules");
                }

                var query = new GetAllSchedulesQuery(courseId);
                var schedules = await _mediator.Send(query);

                return Ok(new ApiResponse<IEnumerable<ScheduleDto>>
                {
                    Success = true,
                    Message = "Schedules retrieved successfully",
                    Data = schedules
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving schedules");
                return Ok(new ApiResponse<IEnumerable<ScheduleDto>>
                {
                    Success = true,
                    Message = "Belum ada schedules yang ditambahkan",
                    Data = new List<ScheduleDto>()
                });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ScheduleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetScheduleById(int id)
        {
            _logger.LogInformation("Fetching schedule with ID: {ScheduleId}", id);

            var query = new GetScheduleByIdQuery(id);
            var schedule = await _mediator.Send(query);

            if (schedule == null)
            {
                _logger.LogWarning("Schedule with ID {ScheduleId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Schedule with ID {id} not found"));
            }
            return Ok(ApiResponse<ScheduleDto>.SuccessResult(schedule));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ScheduleDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateSchedule(CreateScheduleDto createScheduleDto)
        {
            try
            {
                _logger.LogInformation("Creating new schedule for CourseId: {CourseId}", createScheduleDto.CourseId);

                var command = new CreateScheduleCommand(createScheduleDto);
                var schedule = await _mediator.Send(command);

                var response = ApiResponse<ScheduleDto>.SuccessResult(schedule, "Schedule created successfully");
                return CreatedAtAction(nameof(GetScheduleById), new { id = schedule.Id }, response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to create schedule: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ScheduleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSchedule(int id, UpdateScheduleDto updateScheduleDto)
        {
            try
            {
                _logger.LogInformation("Updating schedule with ID: {ScheduleId}", id);

                var command = new UpdateScheduleCommand(id, updateScheduleDto);
                var schedule = await _mediator.Send(command);

                if (schedule == null)
                {
                    _logger.LogWarning("Schedule with ID {ScheduleId} not found for update", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Schedule with ID {id} not found"));
                }
                return Ok(ApiResponse<ScheduleDto>.SuccessResult(schedule, "Schedule updated successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to update schedule: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            try
            {
                _logger.LogInformation("Deleting schedule with ID: {ScheduleId}", id);

                var command = new DeleteScheduleCommand(id);
                var result = await _mediator.Send(command);

                if (!result)
                {
                    _logger.LogWarning("Schedule with ID {ScheduleId} not found or cannot be deleted", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Schedule with ID {id} not found or has associated items"));
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Failed to delete schedule: {Error}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }
    }
}