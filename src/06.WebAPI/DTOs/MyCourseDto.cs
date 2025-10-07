namespace MyApp.WebAPI.DTOs
{
    public sealed class MyCourseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? CategoryTitle { get; set; }
        public string? CourseTitle { get; set; }
        public DateTimeOffset ScheduleAt { get; set; }
    }

    public sealed class CreateMyCourseDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
    }

    public sealed class UpdateMyCourseDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
    }
}