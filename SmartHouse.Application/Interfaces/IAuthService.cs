using SmartHouse.Domain.Models.DTOs;
using SmartHouse.Domain.Models.ReseponseModels;

namespace SmartHouse.Infrastructure.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> RegisterUserAsync(UserRegistrationDto userDto);
        Task<bool> EmailExistsAsync(string email);
        Task<UserDto> GetUserByIdAsync(Guid userId);
        Task<LoginResponse> LoginAsync(UserLoginDto loginDto);
        Task<LoginResponse> RefreshTokenAsync(string token);
        Task LogoutAsync();
        Task<UserDto> UpdateProfileAsync(Guid userId, UserUpdateDto userUpdateDto);

    }
}
