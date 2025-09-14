using System.ComponentModel.DataAnnotations;

namespace Tescra.Api.DTOs;

public class UpdateProfileDto
{
    [MaxLength(140)]
    public string? Headline { get; set; }

    public List<string>? Skills { get; set; }
}

public class ResumeTextDto
{
    [Required]
    public string Text { get; set; } = string.Empty;
}

