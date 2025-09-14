using System.ComponentModel.DataAnnotations;

namespace Tescra.Api.DTOs;

public class SendMessageDto
{
    [Required]
    public string Body { get; set; } = string.Empty;
}

