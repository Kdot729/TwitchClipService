using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipService.Dtos;
using TwitchClipService.Models;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig, DocumentExistenceChecker<ClipModel> documentExistenceChecker)
    {
        private readonly IMongoCollection<ClipModel> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipModel>(mongoConfig.Value.CollectionName);
        private readonly DocumentExistenceChecker<ClipModel> _documentExistenceChecker = documentExistenceChecker;

        public async Task<bool> InsertClipAsync(ClipDto clipDto)
        {
            var clipModel = new ClipModel
            {
                // Leave Id unset so Mongo generates its own ObjectId
                ClipId         = clipDto.Id,
                Url            = clipDto.Url,
                EmbedUrl       = clipDto.EmbedUrl,
                BroadcasterId  = clipDto.BroadcasterId,
                BroadcasterName= clipDto.BroadcasterName,
                CreatorId      = clipDto.CreatorId,
                CreatorName    = clipDto.CreatorName,
                VideoId        = clipDto.VideoId,
                GameId         = clipDto.GameId,
                Language       = clipDto.Language,
                Title          = clipDto.Title,
                ViewCount      = clipDto.ViewCount,
                CreatedAt      = clipDto.CreatedAt,
                ThumbnailUrl   = clipDto.ThumbnailUrl,
                Duration       = clipDto.Duration,
                VodOffset      = clipDto.VodOffset,
                IsFeatured     = clipDto.IsFeatured
            };

            bool documentExists = await _documentExistenceChecker.DocumentExistsAsync(clip => clip.ClipId, clipModel.ClipId);

            if (documentExists)
            {
                return false;
            }

            await _clipsCollection.InsertOneAsync(clipModel);

            return true;
        }
    }
}
