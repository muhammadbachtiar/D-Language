
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class PaymentMethod:BaseEntity
    {
        [Required, MaxLength(100)]
        public string Title { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}