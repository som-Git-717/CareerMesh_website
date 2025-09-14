using MongoDB.Driver;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class BookingService
{
    private readonly MongoContext _ctx;
    public BookingService(MongoContext ctx) { _ctx = ctx; }

    private IMongoCollection<Booking> Bookings => _ctx.GetCollection<Booking>(Collections.Bookings);
    private IMongoCollection<MentorProfile> Mentors => _ctx.GetCollection<MentorProfile>(Collections.MentorProfiles);

    public async Task<Booking> BookAsync(string mentorUserId, string learnerId, DateTime slot)
    {
        // ensure slot exists
        var mentor = await Mentors.Find(m => m.UserId == mentorUserId).FirstOrDefaultAsync();
        if (mentor == null || !mentor.Slots.Contains(slot)) throw new InvalidOperationException("slot_unavailable");
        // ensure not already booked
        var exists = await Bookings.Find(b => b.MentorId == mentorUserId && b.Slot == slot).FirstOrDefaultAsync();
        if (exists != null) throw new InvalidOperationException("slot_taken");
        var booking = new Booking { MentorId = mentorUserId, LearnerId = learnerId, Slot = slot, Status = BookingStatus.Confirmed, CreatedAt = DateTime.UtcNow };
        await Bookings.InsertOneAsync(booking);
        // Remove slot from mentor availability
        mentor.Slots.Remove(slot);
        await Mentors.ReplaceOneAsync(m => m.Id == mentor.Id, mentor);
        return booking;
    }
}

