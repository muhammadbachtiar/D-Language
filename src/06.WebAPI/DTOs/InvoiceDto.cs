namespace MyApp.WebAPI.DTOs
{
    public sealed class InvoiceDto
    {
        public int Id { get; set; }
        public string? NumberInvoice { get; set; }
        public string? UserEmail { get; set; }
        public string? UserName { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? PaymentMethodImageUrl { get; set; }
        public int TotalCourse { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTimeOffset PaidAt { get; set; }
        public List<InvoiceItemDto> InvoiceItem { get; set; } = new List<InvoiceItemDto>();
    }

    public sealed class CreateInvoiceDto
    {
        public int UserId { get; set; }
        public int PaymentMethodId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CreateInvoiceItemDto> Items { get; set; } = new List<CreateInvoiceItemDto>();
    }
    public sealed class CheckoutDto
    {
        //public int UserId { get; set; }
        public int PaymentMethodId { get; set; }
        public List<int> CartItemIds { get; set; } = new List<int>();
    }
}