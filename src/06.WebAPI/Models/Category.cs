
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.WebAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required, MaxLength(120)]
        public string Title { get; set; } = default!;
        [Required, MaxLength(1000)]
        public string Description { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}