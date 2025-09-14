using MongoDB.Driver;
using System.Text.Json;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class JobService
{
    private readonly MongoContext _ctx;
    private readonly ICacheService _cache;

    public JobService(MongoContext ctx, ICacheService cache)
    {
        _ctx = ctx; _cache = cache;
    }

    private IMongoCollection<Job> Jobs => _ctx.GetCollection<Job>(Collections.Jobs);

    public async Task<(IEnumerable<Job> items, long total)> SearchAsync(string? skillsCsv, string? sort, int page, int pageSize)
    {
        var cacheKey = $"jobs:{skillsCsv}:{sort}:{page}:{pageSize}";
        var cached = await _cache.GetAsync<(List<Job> items, long total)?>(cacheKey);
        if (cached != null) return (cached.Value.items, cached.Value.total);

        var filter = Builders<Job>.Filter.Empty;
        if (!string.IsNullOrWhiteSpace(skillsCsv))
        {
            var skills = skillsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            filter &= Builders<Job>.Filter.All(j => j.Skills, skills);
        }
        var query = Jobs.Find(filter);
        if (!string.IsNullOrWhiteSpace(sort))
        {
            // example: -createdAt or createdAt
            var desc = sort.StartsWith('-');
            var field = desc ? sort.Substring(1) : sort;
            var sortDef = desc ? Builders<Job>.Sort.Descending(field) : Builders<Job>.Sort.Ascending(field);
            query = query.Sort(sortDef);
        }
        else
        {
            query = query.SortByDescending(j => j.CreatedAt);
        }
        var total = await query.CountDocumentsAsync();
        var items = await query.Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();

        await _cache.SetAsync(cacheKey, (items, total), TimeSpan.FromMinutes(10));
        return (items, total);
    }

    public async Task<Job> CreateAsync(Job job)
    {
        job.CreatedAt = DateTime.UtcNow;
        await Jobs.InsertOneAsync(job);
        await InvalidateCachesAsync();
        return job;
    }

    public async Task UpdateAsync(string jobId, Action<Job> updater)
    {
        var job = await Jobs.Find(j => j.Id == jobId).FirstOrDefaultAsync();
        if (job == null) throw new KeyNotFoundException("job_not_found");
        updater(job);
        await Jobs.ReplaceOneAsync(j => j.Id == jobId, job);
        await InvalidateCachesAsync();
    }

    private async Task InvalidateCachesAsync()
    {
        // Simple: rely on TTL; optionally clear broad key prefix (skipped for simplicity)
        await Task.CompletedTask;
    }
}

