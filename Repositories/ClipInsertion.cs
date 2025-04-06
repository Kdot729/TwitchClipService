using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipService.DTOs;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipDTO> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipDTO>(mongoConfig.Value.CollectionName);

        public async Task InsertClipAsync(ClipDTO clip)
        {
            await _clipsCollection.InsertOneAsync(clip);
        }
    }
}
