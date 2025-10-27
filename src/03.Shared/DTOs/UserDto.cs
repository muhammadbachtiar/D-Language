
using System.ComponentModel.DataAnnotations;

namespace MyApp.Shared.DTOs
{
    public sealed class UserDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Role { get; set; } = default!;

        public bool IsActive { get; set; }
        public List<ClaimDto> Claims { get; set; } = new List<ClaimDto>();
    }

    public sealed class CreateUserDto
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
    }


    public sealed class CreateUserAdminDto
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }

    public sealed class UpdateUserDto
    {
        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string? Password { get; set; }

        public string? Role { get; set; }

        public bool? IsActive { get; set; }
    }

    public class ClaimDto
    {
        public string Type { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<ClaimDto>? Claim { get; set; }
    }
}