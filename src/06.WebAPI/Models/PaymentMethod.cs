
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.WebAPI.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Title { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}