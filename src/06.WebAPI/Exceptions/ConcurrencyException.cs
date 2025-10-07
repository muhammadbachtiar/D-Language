namespace MyApp.WebAPI.Exceptions
{
    /// <summary>
    /// Concurrency Exception
    /// Purpose: Indicate concurrent modification conflict
    /// HTTP Status: 409 Conflict
    /// 
    /// When to use:
    /// - Optimistic concurrency conflicts
    /// - Data was modified by another user
    /// - Version mismatch in updates
    /// 
    /// Example scenario:
    /// 1. User A loads account balance: $1000
    /// 2. User B loads same account: $1000
    /// 3. User A updates balance to $900 (transfer out $100)
    /// 4. User B tries to update balance to $800 (transfer out $200)
    /// 5. Throw ConcurrencyException - data changed since User B loaded it
    /// 
    /// Solution: User B should reload and retry
    /// </summary>
    public class ConcurrencyException : BaseApiException
    {
        public ConcurrencyException(string message, object? details = null) 
            : base(409, "CONCURRENCY_CONFLICT", message, details)
        {
        }
    }
}
