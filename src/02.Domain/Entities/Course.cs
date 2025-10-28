
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Course : BaseEntity
    {
        public int CategoryId { get; set; }
        [Required, MaxLength(150)]
        public string Title { get; set; } = default!;
        [Required, MaxLength(1000)]
        public string Description { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual Category? Category { get; set; }
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();
        public virtual ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
    }
}