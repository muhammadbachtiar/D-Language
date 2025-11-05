
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class PaymentMethod:BaseEntity
    {
        public string Title { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}