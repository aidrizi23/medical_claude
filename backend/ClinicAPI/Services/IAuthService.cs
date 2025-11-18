using ClinicAPI.DTOs;

namespace ClinicAPI.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> Register(RegisterDto dto);
    Task<AuthResponseDto?> Login(LoginDto dto);
    string GenerateJwtToken(int userId, string email, string role);
}
