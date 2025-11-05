using System.ComponentModel.DataAnnotations;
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
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 120 characters.")]
        public string Title { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 1000 characters.")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Image URL is required.")]
        public string ImageUrl { get; set; } = default!;

        [Required(ErrorMessage = "Hero Image URL is required.")]
        public string ImageHeroUrl { get; set; } = default!;
    }


    public sealed class UpdateCategoryDto
    {
        [StringLength(120, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 120 characters.")]
        public string? Title { get; set; }

        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 1000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Image URL is required.")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Hero Image URL is required.")]
        public string? ImageHeroUrl { get; set; }
    }
}