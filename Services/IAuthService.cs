using RoomBookingSystem.DTOs;

namespace RoomBookingSystem.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> Login(LoginDto loginDto);
    Task<AuthResponseDto?> Register(RegisterDto registerDto);
    Task<AuthResponseDto?> RegisterAdmin(RegisterDto registerDto);
}
