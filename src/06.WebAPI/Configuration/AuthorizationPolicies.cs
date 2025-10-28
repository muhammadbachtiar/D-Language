using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MyApp.WebAPI.Configuration
{
    public static class AuthorizationPolicies
    {
        public const string RequireAdminRole = "RequireAdminRole";
        public const string RequireUserRole = "RequireUserRole";
        public static void ConfigurePolicies(AuthorizationOptions options)
        {
            options.AddPolicy(RequireAdminRole, policy =>
                policy.RequireRole(ClaimTypes.Role,"Admin"));

            options.AddPolicy(RequireUserRole, policy =>
                policy.RequireRole(ClaimTypes.Role,"User", "Admin"));            
        }
    }
}
