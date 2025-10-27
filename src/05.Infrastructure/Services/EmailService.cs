using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MyApp.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using MyApp.Application.Interfaces;

namespace MyApp.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly AppSettings _appSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(EmailSettings emailSettings, AppSettings appSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings;
            _appSettings = appSettings;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = body
                };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, 
                    _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
                
                await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                throw;
            }
        }

        public async Task SendEmailConfirmationAsync(string toEmail, string userName, string userId, string token)
        {
            var confirmationLink = $"{_appSettings.ApplicationUrl}/api/auth/confirm-email?userId={userId}&token={Uri.EscapeDataString(token)}";

            var subject = "Confirm Your Email - D-Language";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f9f9f9; padding: 30px; }}
                        .button {{ display: inline-block; background-color: #4CAF50; color: white; 
                                  padding: 12px 30px; text-decoration: none; border-radius: 5px; 
                                  margin: 20px 0; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Welcome to D-Language! 🎉</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <p>Thank you for registering with D-Language. We're excited to have you on board!</p>
                            <p>To complete your registration, please confirm your email address by clicking the button below:</p>
                            <div style='text-align: center;'>
                                <a href='{confirmationLink}' class='button'>Confirm Email</a>
                            </div>
                            <p>Or copy and paste this link in your browser:</p>
                            <p style='word-break: break-all; color: #666;'>{confirmationLink}</p>
                            <p><strong>Note:</strong> This link will expire in 24 hours.</p>
                            <p>If you didn't create an account, please ignore this email.</p>
                        </div>
                        <div class='footer'>
                            <p>© 2025 D-Language. All rights reserved.</p>
                            <p>This is an automated message, please do not reply.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetAsync(string toEmail, string userName, string email, string token)
        {
            // BUAT LINK DI SINI, BUKAN DI HANDLER
            var encodedToken = Uri.EscapeDataString(token).Replace("+", "%2B");
            var resetLink = $"{_appSettings.ClientUrl}/create-password?email={email}&token={encodedToken}";
            
            var subject = "Reset Your Password - D-Language";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #FF5722; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f9f9f9; padding: 30px; }}
                        .button {{ display: inline-block; background-color: #FF5722; color: white; 
                                  padding: 12px 30px; text-decoration: none; border-radius: 5px; 
                                  margin: 20px 0; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Password Reset Request</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <p>We received a request to reset your password for your D-Language account.</p>
                            <p>Click the button below to reset your password:</p>
                            <div style='text-align: center;'>
                                <a href='{resetLink}' class='button'>Reset Password</a>
                            </div>
                            <p>Or copy and paste this link in your browser:</p>
                            <p style='word-break: break-all; color: #666;'>{resetLink}</p>
                            <p><strong>Note:</strong> This link will expire in 1 hour.</p>
                            <p>If you didn't request a password reset, please ignore this email.</p>
                        </div>
                        <div class='footer'>
                            <p>© 2025 D-Language. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "Welcome to D-Language! 🎓";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2196F3; color: white; padding: 20px; text-align: center; }}
                        .content {{ background-color: #f9f9f9; padding: 30px; }}
                        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Your Email is Confirmed! 🎉</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <p>Your email has been successfully confirmed!</p>
                            <p>You can now enjoy full access to D-Language platform:</p>
                            <ul>
                                <li>📚 Browse and enroll in language courses</li>
                                <li>🎓 Track your learning progress</li>
                                <li>💬 Connect with other learners</li>
                                <li>🏆 Earn certificates</li>
                            </ul>
                            <p>Ready to start your language learning journey?</p>
                            <p>Happy learning! 🚀</p>
                        </div>
                        <div class='footer'>
                            <p>© 2025 D-Language. All rights reserved.</p>
                        </div>
                    </div>
                </body>
                </html>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }
    }
}