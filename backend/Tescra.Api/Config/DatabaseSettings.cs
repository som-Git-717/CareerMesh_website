namespace Tescra.Api.Config;

public class DatabaseSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "tescra";
}

