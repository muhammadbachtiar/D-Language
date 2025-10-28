using MyApp.Domain.Entities;

namespace MyApp.Application.Interfaces
{
    public class AppIdentityResult
    {
        public bool Succeeded { get; set; }
        public IEnumerable<string> Errors { get; set; } = new List<string>();
    }

    public class AppSignInResult
    {
        public bool Succeeded { get; set; }
        public bool IsLockedOut { get; set; }
    }

    public interface IIdentityService
    {
        Task<AppSignInResult> CheckPasswordSignInAsync(User user, string password, bool lockoutOnFailure);
        Task UpdateUserAsync(User user);
        Task<User?> FindUserByIdAsync(string userId);
        Task<AppIdentityResult> ConfirmEmailAsync(User user, string token);
        Task<AppIdentityResult> CreateUserAsync(User user, string password);
        Task<string> GenerateEmailConfirmationTokenAsync(User user);
        Task<User?> FindUserByEmailAsync(string email);
        Task<string> GeneratePasswordResetTokenAsync(User user);
        Task<AppIdentityResult> ResetPasswordAsync(User user, string token, string newPassword);
    }
}