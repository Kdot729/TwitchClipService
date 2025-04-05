using MongoDB.Bson;
using MongoDB.Driver;

namespace TwitchClipService.Repositories
{
    public class ClipIndexManager(MongoClientProvider mongoProvider)
    {
    private readonly IMongoCollection<BsonDocument> _clipsCollection = mongoProvider.BsonClipsCollection;

        public async Task EnsureCreatedAtIndexAsync()
        {
            var indexKeys = Builders<BsonDocument>.IndexKeys.Ascending("created_at");
            var options = new CreateIndexOptions { Name = "createdAt_index" };
            var model = new CreateIndexModel<BsonDocument>(indexKeys, options);

            await _clipsCollection.Indexes.CreateOneAsync(model);
        }
    }
}
