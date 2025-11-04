
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string ImageHeroUrl { get; set; } = default!;
        public bool IsActive { get; set; } = true;
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}