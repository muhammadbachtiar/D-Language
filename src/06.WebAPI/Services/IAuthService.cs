using MyApp.WebAPI.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.WebAPI.Services
{
    public interface IAuthService
    {
        Task RequestPasswordResetAsync(RequestPasswordResetDto requestDto);
        Task ResetPasswordAsync(ResetPasswordDto resetDto);
    }
}
