using System.ComponentModel.DataAnnotations;
namespace MyApp.Shared.DTOs
{
    public sealed class ScheduleDto
    {
        public int Id { get; set; }

        public int CourseId { get; set; }

        public string CourseTitle { get; set; } = default!;

        public DateTimeOffset ScheduleAt { get; set; }
    }

    public sealed class CreateScheduleDto
    {
        [Required(ErrorMessage = "Course ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid course.")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Schedule date and time is required.")]
        [DataType(DataType.DateTime)]
        public DateTimeOffset ScheduleAt { get; set; }
        
    }

    public sealed class UpdateScheduleDto
    {
        [Required(ErrorMessage = "Course ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Select a valid course.")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Schedule date and time is required.")]
        [DataType(DataType.DateTime)]
        public DateTimeOffset ScheduleAt { get; set; }
    }

}