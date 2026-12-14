
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OpsPulse.Api.Authentication;
using OpsPulse.Api.Contracts.Auth;
using OpsPulse.Application.Abstractions.Authentication;

namespace OpsPulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(
        IUserService userService,
        IJwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _userService = userService;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userService.ValidateCredentialsAsync(
            request.Username,
            request.Password,
            cancellationToken);

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        var token = _jwtTokenService.GenerateToken(
            user.Id,
            user.Username,
            user.Role);

        return Ok(new LoginResponse(
            token,
            "Bearer",
            _jwtOptions.ExpirationMinutes,
            user.Username,
            user.Role));
    }
}
