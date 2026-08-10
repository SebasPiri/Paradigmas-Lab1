using System.Threading.Tasks;
using Library.VerticalSlice.Api.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.VerticalSlice.Api.Features.Auth;

public record TokenResponse(string token);

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IJwtTokenGenerator tokenGenerator, JwtSettings jwtSettings)
    {
        _tokenGenerator = tokenGenerator;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public Task<IActionResult> Login([FromBody] UserDto user)
    {
        if (user.Email == "admin" && user.Password == "1234")
        {
            var token = _tokenGenerator.GenerateToken(1, user.Email, "admin", _jwtSettings);
            return Task.FromResult<IActionResult>(Ok(new TokenResponse(token)));
        }

        return Task.FromResult<IActionResult>(Unauthorized());
    }
}
