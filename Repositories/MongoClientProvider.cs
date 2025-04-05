using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TwitchClipService.DTOs;
using TwitchClipService.Configurations;

namespace TwitchClipService.Repositories
{
    public class MongoClientProvider
    {
        public IMongoCollection<ClipDTO> Clips { get; }

        public MongoClientProvider(IOptions<MongoConfig> mongoConfig)
        {
            var _mongoConfig = mongoConfig.Value;
            var client = new MongoClient(_mongoConfig.ConnectionString);
            var database = client.GetDatabase(_mongoConfig.DatabaseName);
            Clips = database.GetCollection<ClipDTO>(_mongoConfig.CollectionName);
        }
    }
}