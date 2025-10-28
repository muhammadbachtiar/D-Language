using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class InvoiceItem:BaseEntity
    {
        public int InvoiceId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public decimal Price { get; set; }
        public virtual Invoice? Invoice { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Schedule? Schedule { get; set; }
    }
}
