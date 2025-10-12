namespace MyApp.WebAPI.Exceptions
{
    /// <summary>
    /// Business Logic Exception
    /// Purpose: Represent errors in business rules validation
    /// HTTP Status: 400 Bad Request
    /// 
    /// When to use:
    /// - Business rule violations
    /// - Invalid business operations
    /// - Logical errors in user requests
    /// 
    /// Examples:
    /// - Cannot transfer to same account
    /// - Cannot reverse a pending transaction
    /// - Account type doesn't support this operation
    /// </summary>
    public class BusinessLogicException : BaseApiException
    {
        public BusinessLogicException(string message, object? details = null) 
            : base(400, "BUSINESS_LOGIC_ERROR", message, details)
        {
        }

        public BusinessLogicException(string message, Exception innerException, object? details = null) 
            : base(400, "BUSINESS_LOGIC_ERROR", message, innerException, details)
        {
        }
    }
}
