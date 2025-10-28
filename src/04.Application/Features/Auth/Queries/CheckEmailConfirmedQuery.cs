using MediatR;
using MyApp.Base;

namespace MyApp.Application.Features.Auth.Queries
{
    public class CheckEmailConfirmedQuery : IRequest<ApiResponse<bool>>
    {
        public string Email { get; }

        public CheckEmailConfirmedQuery(string email)
        {
            Email = email;
        }
    }
}