using MongoDB.Driver;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class AdminService
{
    private readonly MongoContext _ctx;
    public AdminService(MongoContext ctx) { _ctx = ctx; }

    private IMongoCollection<User> Users => _ctx.GetCollection<User>(Collections.Users);
    private IMongoCollection<Job> Jobs => _ctx.GetCollection<Job>(Collections.Jobs);
    private IMongoCollection<MentorProfile> Mentors => _ctx.GetCollection<MentorProfile>(Collections.MentorProfiles);
    private IMongoCollection<Application> Applications => _ctx.GetCollection<Application>(Collections.Applications);
    private IMongoCollection<Booking> Bookings => _ctx.GetCollection<Booking>(Collections.Bookings);

    public async Task ApproveListingAsync(string listingId)
    {
        var update = Builders<Job>.Update.Set(j => j.Status, ListingStatus.Approved);
        await Jobs.UpdateOneAsync(j => j.Id == listingId, update);
    }

    public async Task<object> GetReportsAsync()
    {
        var signups = await Users.CountDocumentsAsync(Builders<User>.Filter.Empty);
        var jobs = await Jobs.CountDocumentsAsync(Builders<Job>.Filter.Empty);
        var mentors = await Mentors.CountDocumentsAsync(Builders<MentorProfile>.Filter.Empty);
        var apps = await Applications.CountDocumentsAsync(Builders<Application>.Filter.Empty);
        var bookings = await Bookings.CountDocumentsAsync(Builders<Booking>.Filter.Empty);
        return new { signups, jobs, mentors, applications = apps, bookings };
    }
}

