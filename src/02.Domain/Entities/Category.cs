
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Category : BaseEntity
    {
        [Required, MaxLength(120)]
        public string Title { get; set; } = default!;
        [Required, MaxLength(1000)]
        public string Description { get; set; } = default!;
        [Required]
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
        public bool IsActive { get; set; } = true;
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}