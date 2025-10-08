using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using SQLitePCL;

namespace MyApp.WebAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly DlanguageDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(DlanguageDbContext context, IMapper mapper, ILogger<AuthService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task RequestPasswordResetAsync(RequestPasswordResetDto requestDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == requestDto.Email);

            if (user == null)
            {
                _logger.LogInformation("Password reset requested for non-existing email: {Email}", requestDto.Email);
                return;
            }

            var Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

            var resetLink = $"https://d-language.com/reset-password?token={Token}";

            _logger.LogInformation("Password reset link generated for {Email}: {Link}", user.Email, resetLink);

            Console.WriteLine($"[DEBUG] Mock reset link: {resetLink}");
        }


       public async Task ResetPasswordAsync(ResetPasswordDto resetDto)
        {
            if (resetDto.Password != resetDto.ConfirmPassword)
            {
                throw new InvalidOperationException("Password and Confirm Password do not match.");
            }

            if (string.IsNullOrEmpty(resetDto.Token) || resetDto.Token.Length < 10)
            {
                throw new InvalidOperationException("Invalid reset token (mock).");
            }

            var email = resetDto.Token;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            user.Password = HashPassword(resetDto.Password);
            user.UpdatedAt = DateTime.UtcNow;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Password successfully reset for user: {Email}", user.Email);
        }

        private string HashPassword(string password)
        {
            return password;
        }
    }
}