using System.ComponentModel.DataAnnotations;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Schedule: BaseEntity
    {
        public int CourseId { get; set; }
        [Required]
        public DateTimeOffset ScheduleAt { get; set; }
        public virtual Course? Course { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
        public virtual ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
        
    }
}
