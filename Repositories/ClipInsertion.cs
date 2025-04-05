using MongoDB.Driver;
using Microsoft.Extensions.Options;
using TwitchClipService.DTOs;
using TwitchClipService.Configurations;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion
    {
        private readonly IMongoCollection<ClipDTO> _clipsCollection;

        public ClipInsertion(IOptions<MongoConfig> mongConfig)
        {
            var mongoConfig = mongConfig.Value;
            var client = new MongoClient(mongoConfig.ConnectionString);
            var database = client.GetDatabase(mongoConfig.DatabaseName);
            _clipsCollection = database.GetCollection<ClipDTO>(mongoConfig.CollectionName);
        }

        public async Task InsertClipAsync(ClipDTO clip)
        {
            await _clipsCollection.InsertOneAsync(clip);
        }
    }
}
