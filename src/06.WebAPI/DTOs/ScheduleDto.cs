namespace MyApp.WebAPI.DTOs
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
        public int CourseId { get; set; }
        public DateTimeOffset ScheduleAt { get; set; }
    }

    public sealed class UpdateScheduleDto
    {
        public DateTimeOffset ScheduleAt { get; set; }
         public int CourseId { get; set; }
    }

}