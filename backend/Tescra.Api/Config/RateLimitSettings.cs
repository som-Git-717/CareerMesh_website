namespace Tescra.Api.Config;

public class RateLimitSettings
{
    public int WindowSeconds { get; set; } = 60;
    public int MaxRequests { get; set; } = 120;
    public string[] TargetPaths { get; set; } = new[] { "/auth/login", "/auth/register", "/jobs", "/mentors" };
}

