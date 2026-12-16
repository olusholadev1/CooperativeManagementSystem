
using CooperativeManagementSystem.API.DTOs;

namespace CooperativeManagementSystem.API.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto);

        Task<AuthResponseDto> LoginAsync(LoginUserDto dto);
    }
}
