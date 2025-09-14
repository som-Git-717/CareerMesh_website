using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tescra.Api.Models;

public class MentorProfile
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty; // mentor user id

    public List<string> Topics { get; set; } = new();
    public decimal HourlyRate { get; set; }
    public List<DateTime> Slots { get; set; } = new();
    public double Rating { get; set; }
}

