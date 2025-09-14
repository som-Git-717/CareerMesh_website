using MongoDB.Driver;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class MessageService
{
    private readonly MongoContext _ctx;
    public MessageService(MongoContext ctx) { _ctx = ctx; }

    private IMongoCollection<MessageThread> Threads => _ctx.GetCollection<MessageThread>(Collections.Threads);
    private IMongoCollection<Message> Messages => _ctx.GetCollection<Message>(Collections.Messages);

    public async Task<MessageThread> EnsureThreadAsync(string userA, string userB)
    {
        var participants = new List<string> { userA, userB };
        participants.Sort();
        var thread = await Threads.Find(t => t.Participants.Contains(participants[0]) && t.Participants.Contains(participants[1])).FirstOrDefaultAsync();
        if (thread == null)
        {
            thread = new MessageThread { Participants = participants };
            await Threads.InsertOneAsync(thread);
        }
        return thread;
    }

    public async Task<Message> SendAsync(string threadId, string from, string to, string body)
    {
        var msg = new Message { ThreadId = threadId, From = from, To = to, Body = body, CreatedAt = DateTime.UtcNow };
        await Messages.InsertOneAsync(msg);
        return msg;
    }

    public async Task<List<Message>> GetMessagesAsync(string threadId, string userId)
    {
        var thread = await Threads.Find(t => t.Id == threadId).FirstOrDefaultAsync();
        if (thread == null || !thread.Participants.Contains(userId)) throw new UnauthorizedAccessException();
        return await Messages.Find(m => m.ThreadId == threadId).SortBy(m => m.CreatedAt).ToListAsync();
    }
}
