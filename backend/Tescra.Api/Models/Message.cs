using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tescra.Api.Models;

public class Message
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string ThreadId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string From { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string To { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MessageThread
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public List<string> Participants { get; set; } = new();
}
