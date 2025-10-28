using MediatR;
using MyApp.Application.Features.Auth.Queries;
using MyApp.Application.Interfaces;
using MyApp.Base;
using Microsoft.Extensions.Logging;

namespace MyApp.Application.Features.Auth.Handlers
{
    public class CheckEmailConfirmedQueryHandler : IRequestHandler<CheckEmailConfirmedQuery, ApiResponse<bool>>
    {
        private readonly IIdentityService _identityService;
        private readonly ILogger<CheckEmailConfirmedQueryHandler> _logger;

        public CheckEmailConfirmedQueryHandler(IIdentityService identityService, ILogger<CheckEmailConfirmedQueryHandler> logger)
        {
            _identityService = identityService;
            _logger = logger;
        }

        public async Task<ApiResponse<bool>> Handle(CheckEmailConfirmedQuery request, CancellationToken cancellationToken)
        {
            var user = await _identityService.FindUserByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("CheckEmailConfirmed failed: User not found for email: {Email}", request.Email);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "User not found",
                    Data = false
                };
            }

            _logger.LogInformation("Checked email confirmation status for: {Email}. Status: {Status}", request.Email, user.EmailConfirmed);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Email confirmation status retrieved",
                Data = user.EmailConfirmed
            };
        }
    }
}