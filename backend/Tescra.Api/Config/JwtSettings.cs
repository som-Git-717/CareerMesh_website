namespace Tescra.Api.Config;

public class JwtSettings
{
    public string Issuer { get; set; } = "tescra";
    public string Audience { get; set; } = "tescra.web";
    public string SigningKey { get; set; } = "change-this-in-env";
    public int AccessTokenMinutes { get; set; } = 30;
    public int RefreshTokenDays { get; set; } = 7;
}

