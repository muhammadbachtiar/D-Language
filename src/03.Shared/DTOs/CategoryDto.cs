namespace MyApp.Shared.DTOs
{
    public sealed class CategoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
        public bool IsActive { get; set; }
    }

    public sealed class CreateCategoryDto
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
    }
    public sealed class UpdateCategoryDto
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
    }
}