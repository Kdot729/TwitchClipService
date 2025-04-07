using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TwitchClipService.Dtos;
using Twitch.Shared.Repositories;
using Twitch.Shared.Configurations;

namespace TwitchClipService.Repositories
{
    public class BroadcasterClipRepository(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<BsonDocument> _clipsCollection = mongoClientProvider.GetBsonCollection(mongoConfig.Value.CollectionName);
        private readonly static string BROADCASTER_ID = "broadcaster_id";

        public async Task<BroadcasterIdDto?> GetBroadcasterIdAsync(string broadcasterName)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("broadcaster_name", broadcasterName);
            var projection = Builders<BsonDocument>.Projection
                .Include(BROADCASTER_ID)
                .Exclude("_id");

            var document = await _clipsCollection
                .Find(filter)
                .Project<BsonDocument>(projection)
                .FirstOrDefaultAsync()
                .ConfigureAwait(false);

            if (document == null || !document.Contains(BROADCASTER_ID))
                return null;

            return new BroadcasterIdDto
            {
                BroadcasterId = document[BROADCASTER_ID].ToInt64()
            };
        }
    }
}
