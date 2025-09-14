using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tescra.Api.Models;

public class Booking
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string MentorId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string LearnerId { get; set; } = string.Empty;

    public DateTime Slot { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

