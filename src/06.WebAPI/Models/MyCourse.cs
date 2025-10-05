using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class MyCourse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual User? User { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Schedule? Schedule { get; set; }
    }
}
