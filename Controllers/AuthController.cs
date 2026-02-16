using Microsoft.AspNetCore.Mvc;
using RoomBookingSystem.DTOs;
using RoomBookingSystem.Services;

namespace RoomBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.Login(loginDto);
        if (result == null)
            return Unauthorized(new { message = "Email atau password salah" });

        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.Register(registerDto);
        if (result == null)
            return BadRequest(new { message = "Email sudah terdaftar" });

        return Ok(result);
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.RegisterAdmin(registerDto);
        if (result == null)
            return BadRequest(new { message = "Email sudah terdaftar" });

        return Ok(result);
    }
}
