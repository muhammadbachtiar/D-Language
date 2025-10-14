using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using MyApp.WebAPI.Models;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService _scheduleService;
    private readonly ILogger<SchedulesController> _logger;

    public SchedulesController(IScheduleService scheduleService, ILogger<SchedulesController> logger)
    {
        _scheduleService = scheduleService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ScheduleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int? courseId)
    {
        _logger.LogInformation("Fetching schedules{0}", courseId.HasValue ? $" for CourseId = {courseId}" : "");
         try
            {
                var schedules = await _scheduleService.GetAllSchedulesAsync(courseId);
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
        var schedule = await _scheduleService.GetScheduleByIdAsync(id);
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
            var schedule = await _scheduleService.CreateScheduleAsync(createScheduleDto);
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
            var schedule = await _scheduleService.UpdateScheduleAsync(id, updateScheduleDto);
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
        _logger.LogInformation("Deleting schedule with ID: {ScheduleId}", id);
        var result = await _scheduleService.DeleteScheduleAsync(id);
        if (!result)
        {
            _logger.LogWarning("Schedule with ID {ScheduleId} not found or cannot be deleted", id);
            return NotFound(ApiResponse<object>.ErrorResult($"Schedule with ID {id} not found or has associated items"));
        }
        return NoContent();
    }
}