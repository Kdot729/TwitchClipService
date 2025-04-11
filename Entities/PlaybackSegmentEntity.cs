using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace TwitchClipService.Entities
{
    public class PlaybackSegmentEntity
    {
        [BsonElement("video_id")]
        [JsonPropertyName("video_id")]
        public int VideoId { get; set; }

        [BsonElement("title")]
        [JsonPropertyName("title")]
        public required string Title { get; set; }

        [BsonElement("duration")]
        [JsonPropertyName("duration")]
        public double Duration { get; set; }

        [BsonElement("vod_offset")]
        [JsonPropertyName("vod_offset")]
        public int VodOffset { get; set; }
    }
}
