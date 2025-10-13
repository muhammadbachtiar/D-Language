using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.WebAPI.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public decimal Price { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual Invoice? Invoice { get; set; }
        public virtual Course? Course { get; set; }
        
        public virtual Schedule? Schedule { get; set; }
    }
}
