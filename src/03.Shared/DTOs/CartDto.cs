namespace MyApp.Shared.DTOs
{
    public sealed class CartDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public List<CartItemDto> CartItems { get; set; } = new List<CartItemDto>();
    }

    public sealed class CreateCartDto
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
    }

    public sealed class UpdateCartDto
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
    }
}