using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text;
using Tescra.Api.Config;

namespace Tescra.Api.Middleware;

public class RedisRateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly RateLimitSettings _settings;
    private readonly IConnectionMultiplexer? _redis;

    public RedisRateLimitMiddleware(RequestDelegate next, IOptions<RateLimitSettings> options, IConnectionMultiplexer? redis = null)
    {
        _next = next;
        _settings = options.Value;
        _redis = redis;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
        if (_settings.TargetPaths.Any(p => path.StartsWith(p)))
        {
            var key = BuildKey(context);
            var allowed = await IncrementAndCheckAsync(key);
            if (!allowed)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.Response.WriteAsJsonAsync(new { error = "rate_limited" });
                return;
            }
        }

        await _next(context);
    }

    private async Task<bool> IncrementAndCheckAsync(string key)
    {
        if (_redis == null)
        {
            // Fallback: no Redis -> allow
            return true;
        }
        var db = _redis.GetDatabase();
        var count = await db.StringIncrementAsync(key);
        if (count == 1)
        {
            await db.KeyExpireAsync(key, TimeSpan.FromSeconds(_settings.WindowSeconds));
        }
        return count <= _settings.MaxRequests;
    }

    private static string BuildKey(HttpContext ctx)
    {
        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var path = ctx.Request.Path.Value ?? string.Empty;
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(ip + path));
        return $"ratelimit:{Convert.ToHexString(bytes)}";
    }
}

