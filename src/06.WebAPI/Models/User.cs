using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MyApp.WebAPI.Models
{
    public enum UserRole { User , Admin }

    public class User : IdentityUser<int>
    {
        //public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        // [Required, MaxLength(150), EmailAddress]
        // public override string? Email { get; set; } = default!;

        // [Required, MaxLength(500)]
        // public string Password { get; set; } = default!;

        [Required]
        public bool IsActive { get; set; } = true;

        [Required, MaxLength(50)]
        public UserRole Role { get; set; } = UserRole.User;

        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public Cart? Cart { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<MyCourse> MyCourses { get; set; } = new List<MyCourse>();
    }
}
