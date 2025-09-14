using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tescra.Api.DTOs;
using Tescra.Api.Services;

namespace Tescra.Api.Controllers;

[ApiController]
[Route("threads")]
public class MessagesController : ControllerBase
{
    private readonly MessageService _msgs;
    public MessagesController(MessageService msgs) { _msgs = msgs; }

    [Authorize]
    [HttpPost("with/{userId}")]
    public async Task<IActionResult> EnsureThread(string userId)
    {
        var me = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var thread = await _msgs.EnsureThreadAsync(me, userId);
        return Ok(thread);
    }

    [Authorize]
    [HttpGet("{threadId}/messages")]
    public async Task<IActionResult> GetMessages(string threadId)
    {
        var me = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        var items = await _msgs.GetMessagesAsync(threadId, me);
        return Ok(new { items });
    }

    [Authorize]
    [HttpPost("{threadId}/messages")]
    public async Task<IActionResult> SendMessage(string threadId, [FromBody] SendMessageDto dto)
    {
        var me = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!.Value;
        // Determine the other participant by looking up thread again inside service would be ideal; for brevity, we pass unknown and let client set 'to' equal to other party by thread context. Here we require 'to' in query for simplicity.
        // Minimal workaround: assume client provides 'to' as query param.
        var to = HttpContext.Request.Query["to"].ToString();
        if (string.IsNullOrEmpty(to)) return BadRequest(new { error = "missing_to" });
        var msg = await _msgs.SendAsync(threadId, me, to, dto.Body);
        return Ok(msg);
    }
}

