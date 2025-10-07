namespace MyApp.WebAPI.Exceptions
{
    /// <summary>
    /// Insufficient Balance Exception
    /// Purpose: Indicate account doesn't have enough funds
    /// HTTP Status: 400 Bad Request
    /// 
    /// When to use:
    /// - Transfer amount exceeds available balance
    /// - Withdrawal exceeds account limit
    /// 
    /// Example:
    /// throw new InsufficientBalanceException(
    ///     $"Insufficient balance in account {accountNumber}",
    ///     new { required = 1000.00, available = 500.00 }
    /// );
    /// </summary>
    public class InsufficientBalanceException : BaseApiException
    {
        public InsufficientBalanceException(string message, object? details = null) 
            : base(400, "INSUFFICIENT_BALANCE", message, details)
        {
        }
    }
}
