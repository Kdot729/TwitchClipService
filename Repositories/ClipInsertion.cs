using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipService.Dtos;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipDto> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipDto>(mongoConfig.Value.CollectionName);

        public async Task InsertClipAsync(ClipDto clip)
        {
            await _clipsCollection.InsertOneAsync(clip);
        }
    }
}
