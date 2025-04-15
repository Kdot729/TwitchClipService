using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Twitch.Shared.Repositories;
using Twitch.Shared.Configurations;
using TwitchClipService.Models;
using Twitch.Shared.Dtos;

namespace TwitchClipService.Repositories
{
    public class VodSegmentRepository(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipModel> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipModel>(mongoConfig.Value.CollectionName);

        public async Task<VodSegmentDto?> GetVodSegmentAsync(string clipId)
        {
            var filter = Builders<ClipModel>.Filter.Eq(clip => clip.ClipId, clipId);

            var projection = Builders<ClipModel>.Projection.Expression(clip => new VodSegmentDto
            {
                ClipId = clip.ClipId,
                VideoId = clip.VideoId,
                Title = clip.Title,
                Duration = clip.Duration,
                VodOffset = clip.VodOffset
            });

            return await _clipsCollection
                .Find(filter)
                .Project(projection)
                .FirstOrDefaultAsync();
        }
    }
}
