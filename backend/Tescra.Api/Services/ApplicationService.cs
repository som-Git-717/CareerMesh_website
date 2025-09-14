using MongoDB.Driver;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class ApplicationService
{
    private readonly MongoContext _ctx;
    public ApplicationService(MongoContext ctx) { _ctx = ctx; }

    private IMongoCollection<Application> Applications => _ctx.GetCollection<Application>(Collections.Applications);
    private IMongoCollection<Job> Jobs => _ctx.GetCollection<Job>(Collections.Jobs);

    public async Task<Application> ApplyAsync(string jobId, string userId, string? notes)
    {
        var job = await Jobs.Find(j => j.Id == jobId).FirstOrDefaultAsync();
        if (job == null || job.Status == ListingStatus.Rejected) throw new InvalidOperationException("invalid_job");
        var existing = await Applications.Find(a => a.JobId == jobId && a.UserId == userId).FirstOrDefaultAsync();
        if (existing != null) return existing;
        var app = new Application { JobId = jobId, UserId = userId, Notes = notes, Status = ApplicationStatus.Applied, CreatedAt = DateTime.UtcNow };
        await Applications.InsertOneAsync(app);
        return app;
    }

    public async Task<bool> WithdrawAsync(string appId, string userId)
    {
        var app = await Applications.Find(a => a.Id == appId && a.UserId == userId).FirstOrDefaultAsync();
        if (app == null) return false;
        app.Status = ApplicationStatus.Withdrawn;
        await Applications.ReplaceOneAsync(a => a.Id == appId, app);
        return true;
    }
}

