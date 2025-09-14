using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tescra.Api.Models;

public class Job
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public string? Location { get; set; }
    public string Description { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string PostedBy { get; set; } = string.Empty; // recruiter user id

    public ListingStatus Status { get; set; } = ListingStatus.Published;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

