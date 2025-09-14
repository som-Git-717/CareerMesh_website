using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Tescra.Api.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public UserRole Role { get; set; } = UserRole.Learner;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Headline { get; set; }
    public List<string> Skills { get; set; } = new();
    public bool Banned { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

