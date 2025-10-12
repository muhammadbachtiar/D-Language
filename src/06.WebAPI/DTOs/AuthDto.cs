namespace MyApp.WebAPI.DTOs
{
    public class RequestPasswordResetDto
    {
        public string Email { get; set; } = default!;
    }

    public class ResetPasswordDto
    {
        public string Token { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string ConfirmPassword { get; set; } = default!;
    }
    public class ResendConfirmationRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
