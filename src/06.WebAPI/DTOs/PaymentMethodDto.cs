namespace MyApp.WebAPI.DTOs
{
    public sealed class PaymentMethodDto
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
    }
    public sealed class CreatePaymentMethodDto
    {
        public string Title { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
    }
    public sealed class UpdatePaymentMethodDto
    {
        public string Title { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}