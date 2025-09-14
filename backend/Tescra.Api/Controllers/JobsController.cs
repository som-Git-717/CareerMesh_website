using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Tescra.Api.DTOs;
using Tescra.Api.Models;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("jobs")]
public class JobsController : ControllerBase
{
    private readonly JobService _jobs;
    private readonly ApplicationService _apps;
    public JobsController(JobService jobs, ApplicationService apps) { _jobs = jobs; _apps = apps; }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? skills, [FromQuery] string? sort = "-createdAt", [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _jobs.SearchAsync(skills, sort, Math.Max(1, page), Math.Clamp(pageSize, 1, 100));
        return Ok(new { items, total, page, pageSize });
    }

    [Authorize(Roles = nameof(UserRole.Recruiter) + "," + nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostJobDto dto)
    {
        var userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var job = new Job
        {
            Title = dto.Title,
            Company = dto.Company,
            Skills = dto.Skills ?? new(),
            Location = dto.Location,
            Description = dto.Description,
            PostedBy = userId,
            Status = ListingStatus.Published,
            CreatedAt = DateTime.UtcNow
        };
        await _jobs.CreateAsync(job);
        return Created($"/jobs/{job.Id}", job);
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(string id, [FromBody] PostJobDto dto)
    {
        var userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        await _jobs.UpdateAsync(id, j =>
        {
            if (j.PostedBy != userId && role != nameof(UserRole.Admin)) throw new UnauthorizedAccessException();
            j.Title = dto.Title;
            j.Company = dto.Company;
            j.Skills = dto.Skills;
            j.Location = dto.Location;
            j.Description = dto.Description;
        });
        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Learner))]
    [HttpPost("{id}/apply")]
    public async Task<IActionResult> Apply(string id, [FromBody] ApplyJobDto dto)
    {
        var userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var app = await _apps.ApplyAsync(id, userId, dto?.Notes);
        return Ok(app);
    }
}
