namespace TuApp.Application.DTOs;

public class LoginResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string? Token { get; set; }
    public string? Username { get; set; }
    public string? Role { get; set; }
}