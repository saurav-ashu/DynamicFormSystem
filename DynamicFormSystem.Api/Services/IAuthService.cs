using DynamicFormSystem.Api.Data;
using DynamicFormSystem.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DynamicFormSystem.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(string username, string password);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;

    public AuthService(AppDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        var (token, expiresAt) = _tokenService.GenerateToken(user);
        return new LoginResponseDto { Token = token, Username = user.Username, ExpiresAt = expiresAt };
    }
}