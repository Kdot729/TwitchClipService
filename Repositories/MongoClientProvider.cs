using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TwitchClipService.DTOs;
using TwitchClipService.Configurations;
using MongoDB.Bson;

namespace TwitchClipService.Repositories
{
public class MongoClientProvider
{
    public IMongoDatabase Database;
    public IMongoCollection<BsonDocument> BsonClipsCollection { get; }
    public IMongoCollection<ClipDTO> ClipDtoCollection { get; }

        public MongoClientProvider(IOptions<MongoConfig> mongoConfig)
        {
            var _mongoConfig = mongoConfig.Value;
            var client = new MongoClient(_mongoConfig.ConnectionString);
            Database = client.GetDatabase(_mongoConfig.DatabaseName);
            BsonClipsCollection = Database.GetCollection<BsonDocument>(_mongoConfig.CollectionName);
            ClipDtoCollection = Database.GetCollection<ClipDTO>(_mongoConfig.CollectionName);
        }
    }
}