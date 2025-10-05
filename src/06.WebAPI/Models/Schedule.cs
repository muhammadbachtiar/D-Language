using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        [Required]
        public DateTimeOffset ScheduleAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual Course? Course { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
        public virtual ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
        
    }
}
