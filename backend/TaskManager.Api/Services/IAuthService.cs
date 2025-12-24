using TaskManager.Api.Models.DTOs;
using TaskManager.Api.Models.Entities;

namespace TaskManager.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);

    Task<LoginResponse> RegisterAsync(RegisterRequest request);
    Task<User> GetUserByEmailAsync(string email);
    string GenerateJwtToken(User user);
}