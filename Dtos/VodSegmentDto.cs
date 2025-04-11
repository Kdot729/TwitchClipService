using System.Text.Json.Serialization;
using TwitchClipService.Entities;
using TwitchClipService.Interfaces;

namespace TwitchClipService.Dtos
{
    public class VodSegmentDto : PlaybackSegmentEntity, IHasClipId
    {
        [JsonPropertyName("clip_id")]
        public required string ClipId { get; set; }
    }
}
