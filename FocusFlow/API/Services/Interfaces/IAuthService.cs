using FocusFlow.API.Models.DTOs;
using FocusFlow.API.Models.Requests;

namespace FocusFlow.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> LoginAsync(LoginRequest request);
    }
}
