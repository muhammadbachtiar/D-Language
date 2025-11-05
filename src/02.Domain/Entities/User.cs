using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MyApp.Domain.Entities
{
    public enum UserRole { User , Admin }

    public class User : IdentityUser<int>
    {
        public string Name { get; set; } = default!;
        public bool IsActive { get; set; } = true;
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