using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Course : BaseEntity
    {
        public int CategoryId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual Category? Category { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
        public virtual ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
    }
}