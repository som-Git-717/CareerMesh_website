using System.ComponentModel.DataAnnotations;

namespace Tescra.Api.DTOs;

public class MentorSlotsDto
{
    [Required]
    public List<DateTime> Slots { get; set; } = new();
    public decimal? HourlyRate { get; set; }
    public List<string>? Topics { get; set; }
}

public class BookSlotDto
{
    [Required]
    public DateTime Slot { get; set; }
}

