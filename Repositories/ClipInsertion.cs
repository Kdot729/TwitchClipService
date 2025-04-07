using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipService.Dtos;
using TwitchClipService.Models;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<ClipModel> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipModel>(mongoConfig.Value.CollectionName);

        public async Task InsertClipAsync(ClipDto dto)
        {
            var model = new ClipModel
            {
                // Leave Id unset so Mongo generates its own ObjectId
                TwitchId       = dto.Id,
                Url            = dto.Url,
                EmbedUrl       = dto.EmbedUrl,
                BroadcasterId  = dto.BroadcasterId,
                BroadcasterName= dto.BroadcasterName,
                CreatorId      = dto.CreatorId,
                CreatorName    = dto.CreatorName,
                VideoId        = dto.VideoId,
                GameId         = dto.GameId,
                Language       = dto.Language,
                Title          = dto.Title,
                ViewCount      = dto.ViewCount,
                CreatedAt      = dto.CreatedAt,
                ThumbnailUrl   = dto.ThumbnailUrl,
                Duration       = dto.Duration,
                VodOffset      = dto.VodOffset,
                IsFeatured     = dto.IsFeatured
            };

            await _clipsCollection.InsertOneAsync(model);
        }
    }
}
