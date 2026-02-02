using SharedLibraries.DTOs;
using SharedLibraries.Responses;

namespace SharedLibraries.Services
{
    public interface IUserAccount
    {
        Task<GeneralResponse> CreateAsync(Register user);
        Task<LoginResponse> SignInAsync(Login user);
        Task<LoginResponse> RefreshTokenAsync(RefreshToken token);
    }
}
