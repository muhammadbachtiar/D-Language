namespace MyApp.WebAPI.DTOs
{
    public sealed class CartDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Name { get; set; }
    }

    public sealed class CreateCartDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
    }

    public sealed class UpdateCartDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
    }
}