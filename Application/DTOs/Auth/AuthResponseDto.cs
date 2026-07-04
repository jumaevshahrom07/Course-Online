using Application.DTOs.UserDto;

namespace Application.DTOs.Auth;

public class AuthResponseDto
{
    public UserGetDto User { get; set; } = null!;
    public string Token { get; set; } = null!;
}