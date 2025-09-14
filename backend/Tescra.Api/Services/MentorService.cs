using MongoDB.Driver;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class MentorService
{
    private readonly MongoContext _ctx;
    private readonly ICacheService _cache;
    public MentorService(MongoContext ctx, ICacheService cache) { _ctx = ctx; _cache = cache; }

    private IMongoCollection<MentorProfile> Mentors => _ctx.GetCollection<MentorProfile>(Collections.MentorProfiles);

    public async Task<(IEnumerable<MentorProfile> items, long total)> SearchAsync(string? topic, decimal? priceLte, int page, int pageSize)
    {
        var key = $"mentors:{topic}:{priceLte}:{page}:{pageSize}";
        var cached = await _cache.GetAsync<(List<MentorProfile> items, long total)?>(key);
        if (cached != null) return (cached.Value.items, cached.Value.total);

        var filter = Builders<MentorProfile>.Filter.Empty;
        if (!string.IsNullOrWhiteSpace(topic))
            filter &= Builders<MentorProfile>.Filter.AnyEq(m => m.Topics, topic);
        if (priceLte.HasValue)
            filter &= Builders<MentorProfile>.Filter.Lte(m => m.HourlyRate, priceLte.Value);

        var query = Mentors.Find(filter).SortBy(m => m.HourlyRate);
        var total = await query.CountDocumentsAsync();
        var items = await query.Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
        await _cache.SetAsync(key, (items, total), TimeSpan.FromMinutes(10));
        return (items, total);
    }

    public async Task UpsertSlotsAsync(string userId, List<DateTime> slots, decimal? hourlyRate, List<string>? topics)
    {
        var existing = await Mentors.Find(m => m.UserId == userId).FirstOrDefaultAsync();
        if (existing == null)
        {
            existing = new MentorProfile { UserId = userId, Slots = slots, HourlyRate = hourlyRate ?? 0, Topics = topics ?? new() };
            await Mentors.InsertOneAsync(existing);
        }
        else
        {
            existing.Slots = slots;
            if (hourlyRate.HasValue) existing.HourlyRate = hourlyRate.Value;
            if (topics != null) existing.Topics = topics;
            await Mentors.ReplaceOneAsync(m => m.Id == existing.Id, existing);
        }
    }
}

