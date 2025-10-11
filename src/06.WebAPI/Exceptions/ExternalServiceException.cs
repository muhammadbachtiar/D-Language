namespace MyApp.WebAPI.Exceptions
{
    /// <summary>
    /// External Service Exception
    /// Purpose: Indicate failure in external service call
    /// HTTP Status: 502 Bad Gateway
    /// 
    /// When to use:
    /// - Third-party API failures
    /// - External payment gateway errors
    /// - Email/SMS service unavailable
    /// - Database connection failures
    /// 
    /// Example:
    /// try {
    ///     await paymentGateway.ProcessPayment();
    /// }
    /// catch (HttpRequestException ex) {
    ///     throw new ExternalServiceException(
    ///         "Payment gateway unavailable",
    ///         ex,
    ///         new { service = "PaymentGateway", endpoint = "/api/payment" }
    ///     );
    /// }
    /// 
    /// Why 502?
    /// - Indicates problem with external dependency, not our server
    /// - Client can retry or use fallback
    /// </summary>
    public class ExternalServiceException : BaseApiException
    {
        public ExternalServiceException(string message, object? details = null) 
            : base(502, "EXTERNAL_SERVICE_ERROR", message, details)
        {
        }

        public ExternalServiceException(string message, Exception innerException, object? details = null) 
            : base(502, "EXTERNAL_SERVICE_ERROR", message, innerException, details)
        {
        }
    }
}
