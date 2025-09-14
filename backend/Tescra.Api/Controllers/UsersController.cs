using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tescra.Api.DTOs;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("me")]
public class UsersController : ControllerBase
{
    private readonly UserService _users;
    private readonly ResumeMlClient _ml;
    public UsersController(UserService users, ResumeMlClient ml) { _users = users; _ml = ml; }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetMe()
    {
        var id = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        if (string.IsNullOrEmpty(id)) return Unauthorized();
        var user = await _users.GetByIdAsync(id);
        if (user == null) return NotFound();
        user.PasswordHash = ""; // hide
        return Ok(user);
    }

    [Authorize]
    [HttpPatch]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var id = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value!;
        await _users.UpdateProfileAsync(id, dto.Headline, dto.Skills);
        return NoContent();
    }

    [Authorize]
    [HttpPost("resume")]
    public async Task<IActionResult> ProcessResume([FromBody] ResumeTextDto dto, CancellationToken ct)
    {
        var result = await _ml.ExtractEntitiesAsync(dto.Text, ct);
        return Ok(new { entities = result });
    }
}

