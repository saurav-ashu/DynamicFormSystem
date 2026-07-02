namespace DynamicFormSystem.Api.DTOs;

public class LoginRequestDto
{
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class LoginResponseDto
{
    public string Token { get; set; } = default!;
    public string Username { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
}