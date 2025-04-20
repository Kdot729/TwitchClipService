

using TwitchClipService.Dtos;
using TwitchClipService.Models;

namespace TwitchClipService.Utilities
{
    public static class ClipMapper
    {
        public static ClipModel DtoToModel(ClipDto clipDto)
        {
            return new ClipModel
            {
                // Leave Id unset so Mongo generates its own ObjectId
                ClipId          = clipDto.Id,
                Url             = clipDto.Url,
                EmbedUrl        = clipDto.EmbedUrl,
                BroadcasterId   = clipDto.BroadcasterId,
                BroadcasterName = clipDto.BroadcasterName,
                CreatorId       = clipDto.CreatorId,
                CreatorName     = clipDto.CreatorName,
                VideoId         = clipDto.VideoId,
                GameId          = clipDto.GameId,
                Language        = clipDto.Language,
                Title           = clipDto.Title,
                ViewCount       = clipDto.ViewCount,
                CreatedAt       = clipDto.CreatedAt,
                ThumbnailUrl    = clipDto.ThumbnailUrl,
                Duration        = clipDto.Duration,
                VodOffset       = clipDto.VodOffset,
                IsFeatured      = clipDto.IsFeatured
            };
        }
    }
}
