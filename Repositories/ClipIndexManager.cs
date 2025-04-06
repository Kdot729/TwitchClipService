using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;

namespace TwitchClipService.Repositories
{
    public class ClipIndexManager(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
    private readonly IMongoCollection<BsonDocument> _clipsCollection = mongoClientProvider.GetBsonCollection(mongoConfig.Value.CollectionName);

        public async Task EnsureCreatedAtIndexAsync()
        {
            var indexKeys = Builders<BsonDocument>.IndexKeys.Ascending("created_at");
            var options = new CreateIndexOptions { Name = "createdAt_index" };
            var model = new CreateIndexModel<BsonDocument>(indexKeys, options);

            await _clipsCollection.Indexes.CreateOneAsync(model);
        }
    }
}
