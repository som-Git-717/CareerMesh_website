using MongoDB.Driver;
using Tescra.Api.Auth;
using Tescra.Api.Data;
using Tescra.Api.Models;

namespace Tescra.Api.Services;

public class UserService
{
    private readonly MongoContext _ctx;
    private readonly PasswordHasher _hasher;

    public UserService(MongoContext ctx, PasswordHasher hasher)
    {
        _ctx = ctx; _hasher = hasher;
    }

    private IMongoCollection<User> Users => _ctx.GetCollection<User>(Collections.Users);
    private IMongoCollection<RefreshToken> Tokens => _ctx.GetCollection<RefreshToken>(Collections.RefreshTokens);

    public async Task<User?> GetByEmailAsync(string email) =>
        await Users.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<User?> GetByIdAsync(string id) =>
        await Users.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<User> CreateAsync(string name, string email, string password, UserRole role)
    {
        var exists = await GetByEmailAsync(email);
        if (exists != null) throw new InvalidOperationException("email_in_use");
        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = _hasher.Hash(password),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
        await Users.InsertOneAsync(user);
        return user;
    }

    public async Task UpdateProfileAsync(string userId, string? headline, List<string>? skills)
    {
        var update = Builders<User>.Update
            .Set(u => u.Headline, headline)
            .Set(u => u.Skills, skills ?? new List<string>());
        await Users.UpdateOneAsync(u => u.Id == userId, update);
    }

    public async Task<bool> VerifyPasswordAsync(User user, string password)
        => _hasher.Verify(password, user.PasswordHash);

    public async Task<string> StoreRefreshTokenAsync(string userId, string token, DateTime expiresAt)
    {
        // Store hash of token
        var hash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token)));
        var model = new RefreshToken { UserId = userId, TokenHash = hash, ExpiresAt = expiresAt };
        await Tokens.InsertOneAsync(model);
        return model.Id!;
    }

    public async Task<bool> ValidateAndRotateRefreshTokenAsync(string userId, string token, DateTime newExpiry)
    {
        var hash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token)));
        var existing = await Tokens.Find(t => t.UserId == userId && t.TokenHash == hash && !t.Revoked && t.ExpiresAt > DateTime.UtcNow).FirstOrDefaultAsync();
        if (existing == null) return false;
        // Revoke old and leave to rely on newly issued token
        var update = Builders<RefreshToken>.Update.Set(t => t.Revoked, true);
        await Tokens.UpdateOneAsync(t => t.Id == existing.Id, update);
        return true;
    }

    public async Task RevokeAllRefreshTokensAsync(string userId)
    {
        var update = Builders<RefreshToken>.Update.Set(t => t.Revoked, true);
        await Tokens.UpdateManyAsync(t => t.UserId == userId && !t.Revoked, update);
    }

    public async Task BanAsync(string userId, bool banned)
    {
        await Users.UpdateOneAsync(u => u.Id == userId, Builders<User>.Update.Set(u => u.Banned, banned));
    }
}

