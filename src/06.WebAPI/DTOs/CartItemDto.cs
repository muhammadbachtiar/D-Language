
namespace MyApp.WebAPI.DTOs
{
    public sealed class CartItemDto
    {
        public int Id { get; set; }

        public int CartId { get; set; }

        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = default!;

        public int ScheduleId { get; set; }
        public CourseDto? Course { get; set; }
        public ScheduleDto? Schedule { get; set; }
        public DateTimeOffset ScheduleAt { get; set; }
    }

    public sealed class CreateCartItemDto
    {
        public int CartId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
    }
    
    public sealed class UpdateCartItemDto
    {
        public int CartId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
    }
}