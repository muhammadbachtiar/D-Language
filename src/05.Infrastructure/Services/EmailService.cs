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
                throw new InvalidOperationException($"Failed to send email to {toEmail}. See inner exception for details.", ex);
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
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
                        body {{ 
                            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
                            line-height: 1.6; 
                            color: #333;
                            background: #f5f5f5;
                            padding: 40px 20px;
                        }}
                        .email-wrapper {{
                            max-width: 600px;
                            margin: 0 auto;
                            background: white;
                            border-radius: 16px;
                            overflow: hidden;
                            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
                        }}
                        .header {{ 
                            background: linear-gradient(135deg, #226957 0%, #1a5244 100%);
                            color: white; 
                            padding: 50px 30px;
                            text-align: center;
                        }}
                        .header h1 {{
                            font-size: 32px;
                            font-weight: 700;
                            margin-bottom: 10px;
                            text-shadow: 0 2px 4px rgba(0,0,0,0.1);
                        }}
                        .header .emoji {{
                            font-size: 48px;
                            display: block;
                            margin-bottom: 15px;
                        }}
                        .content {{ 
                            padding: 40px 30px;
                            background: white;
                        }}
                        .content h2 {{
                            color: #226957;
                            font-size: 24px;
                            margin-bottom: 20px;
                        }}
                        .content p {{
                            color: #555;
                            font-size: 16px;
                            margin-bottom: 15px;
                        }}
                        .button-container {{
                            text-align: center;
                            margin: 35px 0;
                        }}
                        .button {{ 
                            display: inline-block;
                            background: linear-gradient(135deg, #226957 0%, #1a5244 100%);
                            color: white;
                            padding: 16px 40px;
                            text-decoration: none;
                            border-radius: 50px;
                            font-weight: 600;
                            font-size: 16px;
                            box-shadow: 0 10px 30px rgba(34, 105, 87, 0.4);
                            transition: transform 0.3s ease, box-shadow 0.3s ease;
                        }}
                        .button:hover {{
                            transform: translateY(-2px);
                            box-shadow: 0 15px 40px rgba(34, 105, 87, 0.5);
                        }}
                        .link-box {{
                            background: #f8f9fa;
                            padding: 15px;
                            border-radius: 8px;
                            margin: 20px 0;
                            border-left: 4px solid #226957;
                        }}
                        .link-box p {{
                            font-size: 13px;
                            color: #666;
                            word-break: break-all;
                            margin: 0;
                        }}
                        .note-box {{
                            background: #fff3e0;
                            border-left: 4px solid #EA9E1F;
                            padding: 15px;
                            border-radius: 8px;
                            margin: 20px 0;
                        }}
                        .note-box p {{
                            color: #8d5a00;
                            margin: 0;
                            font-size: 14px;
                        }}
                        .footer {{ 
                            background: #f8f9fa;
                            text-align: center; 
                            padding: 30px;
                            border-top: 1px solid #e9ecef;
                        }}
                        .footer p {{
                            color: #6c757d;
                            font-size: 13px;
                            margin: 5px 0;
                        }}
                    </style>
                </head>
                <body>
                    <div class='email-wrapper'>
                        <div class='header'>
                            <span class='emoji'>🎉</span>
                            <h1>Welcome to D-Language!</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <p>Thank you for registering with D-Language. We're excited to have you on board!</p>
                            <p>To complete your registration, please confirm your email address by clicking the button below:</p>
                            <div class='button-container'>
                                <a href='{confirmationLink}' class='button'>✓ Confirm Email</a>
                            </div>
                            <p style='text-align: center; color: #999; font-size: 14px;'>Or copy and paste this link in your browser:</p>
                            <div class='link-box'>
                                <p>{confirmationLink}</p>
                            </div>
                            <div class='note-box'>
                                <p><strong>⏰ Note:</strong> This link will expire in 1 hour.</p>
                            </div>
                            <p style='color: #999; font-size: 14px;'>If you didn't create an account, please ignore this email.</p>
                        </div>
                        <div class='footer'>
                            <p style='font-weight: 600; color: #226957;'>D-Language</p>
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
            var encodedToken = Uri.EscapeDataString(token).Replace("+", "%2B");
            var resetLink = $"{_appSettings.ClientUrl}/create-password?email={email}&token={encodedToken}";
            
            var subject = "Reset Your Password - D-Language";
            var body = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
                        body {{ 
                            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
                            line-height: 1.6; 
                            color: #333;
                            background: #f5f5f5;
                            padding: 40px 20px;
                        }}
                        .email-wrapper {{
                            max-width: 600px;
                            margin: 0 auto;
                            background: white;
                            border-radius: 16px;
                            overflow: hidden;
                            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
                        }}
                        .header {{ 
                            background: linear-gradient(135deg, #EA9E1F 0%, #d68a0d 100%);
                            color: white; 
                            padding: 50px 30px;
                            text-align: center;
                        }}
                        .header h1 {{
                            font-size: 32px;
                            font-weight: 700;
                            margin-bottom: 10px;
                            text-shadow: 0 2px 4px rgba(0,0,0,0.1);
                        }}
                        .header .emoji {{
                            font-size: 48px;
                            display: block;
                            margin-bottom: 15px;
                        }}
                        .content {{ 
                            padding: 40px 30px;
                            background: white;
                        }}
                        .content h2 {{
                            color: #EA9E1F;
                            font-size: 24px;
                            margin-bottom: 20px;
                        }}
                        .content p {{
                            color: #555;
                            font-size: 16px;
                            margin-bottom: 15px;
                        }}
                        .button-container {{
                            text-align: center;
                            margin: 35px 0;
                        }}
                        .button {{ 
                            display: inline-block;
                            background: linear-gradient(135deg, #EA9E1F 0%, #d68a0d 100%);
                            color: white;
                            padding: 16px 40px;
                            text-decoration: none;
                            border-radius: 50px;
                            font-weight: 600;
                            font-size: 16px;
                            box-shadow: 0 10px 30px rgba(234, 158, 31, 0.4);
                            transition: transform 0.3s ease, box-shadow 0.3s ease;
                        }}
                        .button:hover {{
                            transform: translateY(-2px);
                            box-shadow: 0 15px 40px rgba(234, 158, 31, 0.5);
                        }}
                        .link-box {{
                            background: #f8f9fa;
                            padding: 15px;
                            border-radius: 8px;
                            margin: 20px 0;
                            border-left: 4px solid #EA9E1F;
                        }}
                        .link-box p {{
                            font-size: 13px;
                            color: #666;
                            word-break: break-all;
                            margin: 0;
                        }}
                        .note-box {{
                            background: #fff3e0;
                            border-left: 4px solid #EA9E1F;
                            padding: 15px;
                            border-radius: 8px;
                            margin: 20px 0;
                        }}
                        .note-box p {{
                            color: #8d5a00;
                            margin: 0;
                            font-size: 14px;
                        }}
                        .security-box {{
                            background: #e8f5e9;
                            border-left: 4px solid #226957;
                            padding: 15px;
                            border-radius: 8px;
                            margin: 20px 0;
                        }}
                        .security-box p {{
                            color: #1a5244;
                            margin: 0;
                            font-size: 14px;
                        }}
                        .footer {{ 
                            background: #f8f9fa;
                            text-align: center; 
                            padding: 30px;
                            border-top: 1px solid #e9ecef;
                        }}
                        .footer p {{
                            color: #6c757d;
                            font-size: 13px;
                            margin: 5px 0;
                        }}
                    </style>
                </head>
                <body>
                    <div class='email-wrapper'>
                        <div class='header'>
                            <span class='emoji'>🔒</span>
                            <h1>Password Reset Request</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <p>We received a request to reset your password for your D-Language account.</p>
                            <p>Click the button below to reset your password:</p>
                            <div class='button-container'>
                                <a href='{resetLink}' class='button'>🔑 Reset Password</a>
                            </div>
                            <p style='text-align: center; color: #999; font-size: 14px;'>Or copy and paste this link in your browser:</p>
                            <div class='link-box'>
                                <p>{resetLink}</p>
                            </div>
                            <div class='note-box'>
                                <p><strong>⏰ Note:</strong> This link will expire in 1 hour.</p>
                            </div>
                            <div class='security-box'>
                                <p><strong>🛡️ Security Tip:</strong> If you didn't request a password reset, please ignore this email and ensure your account is secure.</p>
                            </div>
                        </div>
                        <div class='footer'>
                            <p style='font-weight: 600; color: #226957;'>D-Language</p>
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
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
                        body {{ 
                            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
                            line-height: 1.6; 
                            color: #333;
                            background: #f5f5f5;
                            padding: 40px 20px;
                        }}
                        .email-wrapper {{
                            max-width: 600px;
                            margin: 0 auto;
                            background: white;
                            border-radius: 16px;
                            overflow: hidden;
                            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
                        }}
                        .header {{ 
                            background: linear-gradient(135deg, #226957 0%, #1a5244 100%);
                            color: white; 
                            padding: 50px 30px;
                            text-align: center;
                        }}
                        .header h1 {{
                            font-size: 32px;
                            font-weight: 700;
                            margin-bottom: 10px;
                            text-shadow: 0 2px 4px rgba(0,0,0,0.1);
                        }}
                        .header .emoji {{
                            font-size: 48px;
                            display: block;
                            margin-bottom: 15px;
                        }}
                        .content {{ 
                            padding: 40px 30px;
                            background: white;
                        }}
                        .content h2 {{
                            color: #226957;
                            font-size: 24px;
                            margin-bottom: 20px;
                        }}
                        .content p {{
                            color: #555;
                            font-size: 16px;
                            margin-bottom: 15px;
                        }}
                        .success-box {{
                            background: linear-gradient(135deg, #c8e6c9 0%, #a5d6a7 100%);
                            padding: 25px;
                            border-radius: 12px;
                            margin: 25px 0;
                            text-align: center;
                            border: 2px solid #226957;
                        }}
                        .success-box p {{
                            color: #1a5244;
                            font-size: 18px;
                            font-weight: 600;
                            margin: 0;
                        }}
                        .features {{
                            margin: 30px 0;
                        }}
                        .feature-item {{
                            background: #f8f9fa;
                            padding: 20px;
                            border-radius: 10px;
                            margin-bottom: 15px;
                            border-left: 4px solid #226957;
                            transition: transform 0.2s ease;
                        }}
                        .feature-item:hover {{
                            transform: translateX(5px);
                        }}
                        .feature-item .icon {{
                            font-size: 24px;
                            margin-right: 10px;
                        }}
                        .feature-item strong {{
                            color: #226957;
                            font-size: 16px;
                        }}
                        .feature-item p {{
                            color: #666;
                            font-size: 14px;
                            margin: 5px 0 0 34px;
                        }}
                        .cta-box {{
                            background: linear-gradient(135deg, #EA9E1F 0%, #d68a0d 100%);
                            padding: 30px;
                            border-radius: 12px;
                            text-align: center;
                            margin: 30px 0;
                        }}
                        .cta-box p {{
                            color: white;
                            font-size: 18px;
                            margin: 0;
                        }}
                        .footer {{ 
                            background: #f8f9fa;
                            text-align: center; 
                            padding: 30px;
                            border-top: 1px solid #e9ecef;
                        }}
                        .footer p {{
                            color: #6c757d;
                            font-size: 13px;
                            margin: 5px 0;
                        }}
                    </style>
                </head>
                <body>
                    <div class='email-wrapper'>
                        <div class='header'>
                            <span class='emoji'>✅</span>
                            <h1>Your Email is Confirmed!</h1>
                        </div>
                        <div class='content'>
                            <h2>Hi {userName},</h2>
                            <div class='success-box'>
                                <p>🎉 Your email has been successfully confirmed!</p>
                            </div>
                            <p>You can now enjoy full access to D-Language platform with all these amazing features:</p>
                            <div class='features'>
                                <div class='feature-item'>
                                    <span class='icon'>📚</span><strong>Browse Language Courses</strong>
                                    <p>Explore our extensive library of language courses tailored to your level</p>
                                </div>
                                <div class='feature-item'>
                                    <span class='icon'>🎓</span><strong>Track Your Progress</strong>
                                    <p>Monitor your learning journey with detailed analytics and insights</p>
                                </div>
                                <div class='feature-item'>
                                    <span class='icon'>💬</span><strong>Connect with Learners</strong>
                                    <p>Join a community of language enthusiasts from around the world</p>
                                </div>
                                <div class='feature-item'>
                                    <span class='icon'>🏆</span><strong>Earn Certificates</strong>
                                    <p>Get recognized for your achievements with official certificates</p>
                                </div>
                            </div>
                            <div class='cta-box'>
                                <p><strong>🚀 Ready to start your language learning journey?</strong></p>
                            </div>
                            <p style='text-align: center; font-size: 18px; color: #226957;'><strong>Happy learning!</strong></p>
                        </div>
                        <div class='footer'>
                            <p style='font-weight: 600; color: #226957;'>D-Language</p>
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