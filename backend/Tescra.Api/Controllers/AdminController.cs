using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tescra.Api.Models;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class AdminController : ControllerBase
{
    private readonly AdminService _admin;
    private readonly UserService _users;
    public AdminController(AdminService admin, UserService users) { _admin = admin; _users = users; }

    [HttpGet("reports")]
    public async Task<IActionResult> Reports()
    {
        var result = await _admin.GetReportsAsync();
        return Ok(result);
    }

    [HttpPost("users/{id}/ban")]
    public async Task<IActionResult> BanUser(string id)
    {
        await _users.BanAsync(id, true);
        return Ok();
    }

    [HttpPost("listings/{id}/approve")]
    public async Task<IActionResult> Approve(string id)
    {
        await _admin.ApproveListingAsync(id);
        return Ok();
    }
}

