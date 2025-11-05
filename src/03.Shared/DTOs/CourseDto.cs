using System.ComponentModel.DataAnnotations;

namespace MyApp.Shared.DTOs
{
    public sealed class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryTitle { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class CreateCourseDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters.")]
        public string Title { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 2000 characters.")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Image URL is required.")]
        public string ImageUrl { get; set; } = default!;

        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0.")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be greater than 0.")]
        public int CategoryId { get; set; }
    }

    public sealed class UpdateCourseDto
    {
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters.")]
        public string? Title { get; set; }

        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 2000 characters.")]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; } 

        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0.")]
        public decimal? Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be greater than 0.")]
        public int? CategoryId { get; set; }
    }
}