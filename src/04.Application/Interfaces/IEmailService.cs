namespace MyApp.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendEmailConfirmationAsync(string toEmail, string userName, string userId, string token);
        Task SendPasswordResetAsync(string toEmail, string userName, string email, string token);
        Task SendWelcomeEmailAsync(string toEmail, string userName);
    }
}