using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual Cart? Cart { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Schedule? Schedule { get; set; }
    }
}
