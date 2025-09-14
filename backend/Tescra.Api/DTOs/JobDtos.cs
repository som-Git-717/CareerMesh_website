using System.ComponentModel.DataAnnotations;

namespace Tescra.Api.DTOs;

public class PostJobDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    [Required]
    public string Company { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public string? Location { get; set; }
    [Required]
    public string Description { get; set; } = string.Empty;
}

public record ApplyJobDto(string? Notes);

