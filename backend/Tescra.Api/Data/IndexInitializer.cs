using MongoDB.Bson;
using MongoDB.Driver;
using Tescra.Api.Models;

namespace Tescra.Api.Data;

public class IndexInitializer
{
    private readonly MongoContext _ctx;
    public IndexInitializer(MongoContext ctx) { _ctx = ctx; }

    public async Task EnsureIndexesAsync()
    {
        // Users: unique email, role, skills
        var users = _ctx.GetCollection<User>(Collections.Users);
        var userIndexKeys = Builders<User>.IndexKeys
            .Ascending(u => u.Email)
            .Ascending(u => u.Role)
            .Ascending(u => u.Skills);
        var emailUnique = new CreateIndexModel<User>(Builders<User>.IndexKeys.Ascending(u => u.Email), new CreateIndexOptions { Unique = true });
        await users.Indexes.CreateOneAsync(emailUnique);
        await users.Indexes.CreateOneAsync(new CreateIndexModel<User>(userIndexKeys));

        // Jobs: createdAt desc, skills, status
        var jobs = _ctx.GetCollection<Job>(Collections.Jobs);
        await jobs.Indexes.CreateOneAsync(new CreateIndexModel<Job>(Builders<Job>.IndexKeys.Descending(j => j.CreatedAt)));
        await jobs.Indexes.CreateOneAsync(new CreateIndexModel<Job>(Builders<Job>.IndexKeys.Ascending(j => j.Skills)));
        await jobs.Indexes.CreateOneAsync(new CreateIndexModel<Job>(Builders<Job>.IndexKeys.Ascending(j => j.Status)));

        // Applications: jobId, userId, status
        var apps = _ctx.GetCollection<Application>(Collections.Applications);
        await apps.Indexes.CreateOneAsync(new CreateIndexModel<Application>(Builders<Application>.IndexKeys.Ascending(a => a.JobId)));
        await apps.Indexes.CreateOneAsync(new CreateIndexModel<Application>(Builders<Application>.IndexKeys.Ascending(a => a.UserId)));
        await apps.Indexes.CreateOneAsync(new CreateIndexModel<Application>(Builders<Application>.IndexKeys.Ascending(a => a.Status)));

        // MentorProfile: topics, hourlyRate
        var mentors = _ctx.GetCollection<MentorProfile>(Collections.MentorProfiles);
        await mentors.Indexes.CreateOneAsync(new CreateIndexModel<MentorProfile>(Builders<MentorProfile>.IndexKeys.Ascending(m => m.Topics)));
        await mentors.Indexes.CreateOneAsync(new CreateIndexModel<MentorProfile>(Builders<MentorProfile>.IndexKeys.Ascending(m => m.HourlyRate)));

        // Bookings: mentorId, learnerId, slot
        var bookings = _ctx.GetCollection<Booking>(Collections.Bookings);
        await bookings.Indexes.CreateOneAsync(new CreateIndexModel<Booking>(Builders<Booking>.IndexKeys.Ascending(b => b.MentorId)));
        await bookings.Indexes.CreateOneAsync(new CreateIndexModel<Booking>(Builders<Booking>.IndexKeys.Ascending(b => b.LearnerId)));
        await bookings.Indexes.CreateOneAsync(new CreateIndexModel<Booking>(Builders<Booking>.IndexKeys.Ascending(b => b.Slot)));

        // Messages: threadId, createdAt (TTL optional)
        var messages = _ctx.GetCollection<Message>(Collections.Messages);
        await messages.Indexes.CreateOneAsync(new CreateIndexModel<Message>(Builders<Message>.IndexKeys.Ascending(m => m.ThreadId)));
        await messages.Indexes.CreateOneAsync(new CreateIndexModel<Message>(Builders<Message>.IndexKeys.Ascending(m => m.CreatedAt)));
        // Optional TTL: uncomment to auto-cleanup after N days
        // await messages.Indexes.CreateOneAsync(new CreateIndexModel<Message>(Builders<Message>.IndexKeys.Ascending(m => m.CreatedAt), new CreateIndexOptions{ ExpireAfter = TimeSpan.FromDays(180) }));

        // RefreshTokens: userId + expiresAt
        var tokens = _ctx.GetCollection<RefreshToken>(Collections.RefreshTokens);
        await tokens.Indexes.CreateOneAsync(new CreateIndexModel<RefreshToken>(Builders<RefreshToken>.IndexKeys.Ascending(t => t.UserId)));
        await tokens.Indexes.CreateOneAsync(new CreateIndexModel<RefreshToken>(Builders<RefreshToken>.IndexKeys.Ascending(t => t.ExpiresAt)));
    }
}

