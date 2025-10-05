using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string NumberInvoice { get; set; } = default!;
        
        public int UserId { get; set; }
        public int PaymentMethodId { get; set; }

        [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; }
        public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        
        public virtual User? User { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
