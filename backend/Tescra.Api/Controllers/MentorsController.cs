using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tescra.Api.DTOs;
using Tescra.Api.Models;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("mentors")]
public class MentorsController : ControllerBase
{
    private readonly MentorService _mentors;
    private readonly BookingService _bookings;
    public MentorsController(MentorService mentors, BookingService bookings) { _mentors = mentors; _bookings = bookings; }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? topic, [FromQuery(Name = "price_lte")] decimal? priceLte, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _mentors.SearchAsync(topic, priceLte, Math.Max(1, page), Math.Clamp(pageSize, 1, 100));
        return Ok(new { items, total, page, pageSize });
    }

    [Authorize(Roles = nameof(UserRole.Mentor))]
    [HttpPost("slots")]
    public async Task<IActionResult> UpsertSlots([FromBody] MentorSlotsDto dto)
    {
        var userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        await _mentors.UpsertSlotsAsync(userId, dto.Slots, dto.HourlyRate, dto.Topics);
        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Learner))]
    [HttpPost("{mentorId}/book")]
    public async Task<IActionResult> Book(string mentorId, [FromBody] BookSlotDto dto)
    {
        var learnerId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var booking = await _bookings.BookAsync(mentorId, learnerId, dto.Slot);
        return Ok(booking);
    }
}

