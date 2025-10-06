
namespace MyApp.WebAPI.DTOs
{
    public sealed class UserDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Role { get; set; } = default!;

        public bool IsActive { get; set; }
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

        public string Role { get; set; } = default!;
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
}