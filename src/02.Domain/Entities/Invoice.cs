using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Invoice: BaseEntity
    {
        public string NumberInvoice { get; set; } = default!;
        public int UserId { get; set; }
        public int PaymentMethodId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
        public virtual User? User { get; set; }
        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
