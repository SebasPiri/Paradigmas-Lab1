using System.Threading.Tasks;
using Library.Clean.Application.DTO;
using Library.Clean.Application.UseCases;
using Library.Clean.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Clean.Api.Controllers;

public record TokenResponse(string token);

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationUseCase _authenticationUseCase;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly JwtSettings _jwtSettings;

    public AuthController(
        IAuthenticationUseCase authenticationUseCase,
        IJwtTokenGenerator tokenGenerator,
        JwtSettings jwtSettings)
    {
        _authenticationUseCase = authenticationUseCase;
        _tokenGenerator = tokenGenerator;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(User user)
    {
        var validUser = await _authenticationUseCase.AuthenticateAsync(user.Email, user.Password);
        if (validUser is null)
            return Unauthorized();

        var token = _tokenGenerator.GenerateToken(validUser.Id, validUser.Email, validUser.Role, _jwtSettings);

        return Ok(new TokenResponse(token));
    }
}
