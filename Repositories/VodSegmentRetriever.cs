using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Twitch.Shared.Repositories;
using Twitch.Shared.Configurations;
using TwitchClipService.Models;
using Twitch.Shared.Dtos;
using TwitchClipService.Utilities;

namespace TwitchClipService.Repositories
{
    public class VodSegmentRetriever(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipModel> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipModel>(mongoConfig.Value.CollectionName);

        public async Task<List<VodSegmentDto>> GetVodSegmentsPaginatedAsync(string broadcasterName,
        int page, int pageSize)
        {
            var filter = Builders<ClipModel>
                .Filter.Eq(clip => clip.BroadcasterName, broadcasterName);

            var totalPages = await _clipsCollection.CountDocumentsAsync(filter);

            if (!PaginationHelper.IsValidPage(page, totalPages, pageSize))
                return [];

            var pageSkip = PaginationHelper.CalculatePageSkip(page, pageSize);

            var projection = Builders<ClipModel>
                .Projection
                .Expression(clip => new VodSegmentDto
                {
                    ClipId    = clip.ClipId,
                    VideoId   = clip.VideoId,
                    Title     = clip.Title,
                    Duration  = clip.Duration,
                    VodOffset = clip.VodOffset
                });

            return await _clipsCollection
                .Find(filter)
                .Project(projection)
                .Skip(pageSkip)
                .Limit(pageSize)
                .ToListAsync();
        }
    }
}
