using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Invoice: BaseEntity
    {
        [Required, MaxLength(50)]
        public string NumberInvoice { get; set; } = default!;
        public int UserId { get; set; }
        public int PaymentMethodId { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal TotalAmount { get; set; }
        public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
        public virtual User? User { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
