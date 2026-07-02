using DynamicFormSystem.Api.DTOs;
using DynamicFormSystem.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicFormSystem.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request.Username, request.Password);
        if (result is null)
            return Unauthorized(new { status = "error", message = "Invalid username or password" });

        return Ok(result);
    }
}