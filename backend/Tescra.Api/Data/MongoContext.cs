using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Tescra.Api.Config;

namespace Tescra.Api.Data;

public class MongoContext
{
    public IMongoDatabase Database { get; }

    public MongoContext(IOptions<DatabaseSettings> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        Database = client.GetDatabase(options.Value.DatabaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string name) => Database.GetCollection<T>(name);
}

