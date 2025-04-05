using MongoDB.Driver;
using TwitchClipService.DTOs;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoProvider)
    {
        private readonly IMongoCollection<ClipDTO> _clipsCollection = mongoProvider.ClipDtoCollection;

        public async Task InsertClipAsync(ClipDTO clip)
        {
            await _clipsCollection.InsertOneAsync(clip);
        }
    }
}
