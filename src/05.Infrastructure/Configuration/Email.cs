namespace MyApp.Infrastructure.Configuration
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = default!;
        public int SmtpPort { get; set; }
        public string SenderName { get; set; } = default!;
        public string SenderEmail { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public bool EnableSsl { get; set; }
    }

    public class AppSettings
    {
        public string ApplicationUrl { get; set; } = default!;
        public string ClientUrl { get; set; } = default!;
    }
}