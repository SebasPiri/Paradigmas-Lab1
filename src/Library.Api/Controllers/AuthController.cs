using System.Threading.Tasks;
using Library.Application.DTO;
using Library.Application.Services;
using Library.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers;

public record TokenResponse(string token);

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public AuthController(
        IAuthenticationService authenticationService,
        IJwtTokenGenerator tokenGenerator,
        JwtSettings jwtSettings)
    {
        _authenticationService = authenticationService;
        _tokenGenerator = tokenGenerator;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(User user)
    {
        var validUser = await _authenticationService.AuthenticateAsync(user.Email, user.Password);
        if (validUser is null)
            return Unauthorized();

        var token = _tokenGenerator.GenerateToken(validUser.Id, validUser.Email, validUser.Role, _jwtSettings);

        return Ok(new TokenResponse(token));
    }
}
