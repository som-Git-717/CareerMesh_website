using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Tescra.Api.Auth;
using Tescra.Api.Config;
using Tescra.Api.DTOs;
using Tescra.Api.Models;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly UserService _users;
    private readonly JwtTokenService _jwt;
    private readonly JwtSettings _jwtSettings;

    public AuthController(UserService users, JwtTokenService jwt, IOptions<JwtSettings> jwtSettings)
    {
        _users = users; _jwt = jwt; _jwtSettings = jwtSettings.Value;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterDto dto)
    {
        try
        {
            var user = await _users.CreateAsync(dto.Name.Trim(), dto.Email.Trim().ToLowerInvariant(), dto.Password, dto.Role);
            var access = _jwt.CreateAccessToken(user);
            var refresh = _jwt.CreateRefreshToken();
            await _users.StoreRefreshTokenAsync(user.Id!, refresh, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays));
            return Ok(new AuthResponse(access, refresh));
        }
        catch (InvalidOperationException)
        {
            return Conflict(new { error = "email_in_use" });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
        if (user == null) return Unauthorized(new { error = "invalid_credentials" });
        if (user.Banned) return Forbid();
        var ok = await _users.VerifyPasswordAsync(user, dto.Password);
        if (!ok) return Unauthorized(new { error = "invalid_credentials" });
        var access = _jwt.CreateAccessToken(user);
        var refresh = _jwt.CreateRefreshToken();
        await _users.StoreRefreshTokenAsync(user.Id!, refresh, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays));
        return Ok(new AuthResponse(access, refresh));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh([FromBody] RefreshDto dto)
    {
        var principal = HttpContext.User;
        var userId = principal?.FindFirst("sub")?.Value ?? principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        var user = await _users.GetByIdAsync(userId);
        if (user == null) return Unauthorized();
        var valid = await _users.ValidateAndRotateRefreshTokenAsync(userId, dto.RefreshToken, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays));
        if (!valid) return Unauthorized();
        var access = _jwt.CreateAccessToken(user);
        var refresh = _jwt.CreateRefreshToken();
        await _users.StoreRefreshTokenAsync(userId, refresh, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays));
        return Ok(new AuthResponse(access, refresh));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        await _users.RevokeAllRefreshTokensAsync(userId);
        return Ok();
    }
}

