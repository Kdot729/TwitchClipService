using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TwitchClipService.Configurations;

namespace TwitchClipService.Repositories
{
    public class ClipIndexManager
    {
        private readonly IMongoCollection<BsonDocument> _clipsCollection;

        public ClipIndexManager(IOptions<MongoConfig> mongoConfig)
        {
            var _mongoConfig = mongoConfig.Value;
            var client      = new MongoClient(_mongoConfig.ConnectionString);
            var db          = client.GetDatabase(_mongoConfig.DatabaseName);
            _clipsCollection = db.GetCollection<BsonDocument>(_mongoConfig.CollectionName);
        }

        public async Task EnsureCreatedAtIndexAsync()
        {
            var indexKeys = Builders<BsonDocument>.IndexKeys.Ascending("created_at");
            var options = new CreateIndexOptions { Name = "createdAt_index" };
            var model = new CreateIndexModel<BsonDocument>(indexKeys, options);

            await _clipsCollection.Indexes.CreateOneAsync(model);
        }
    }
}
