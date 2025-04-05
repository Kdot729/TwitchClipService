using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace TwitchClipService.Shared
{
    public class ClipBase
    {
        [BsonElement("url")]
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [BsonElement("embed_url")]
        [JsonPropertyName("embed_url")]
        public string EmbedUrl { get; set; } = string.Empty;

        [BsonElement("broadcaster_id")]
        [JsonPropertyName("broadcaster_id")]
        public int BroadcasterId { get; set; }

        [BsonElement("broadcaster_name")]
        [JsonPropertyName("broadcaster_name")]
        public string BroadcasterName { get; set; } = string.Empty;

        [BsonElement("creator_id")]
        [JsonPropertyName("creator_id")]
        public int CreatorId { get; set; }

        [BsonElement("creator_name")]
        [JsonPropertyName("creator_name")]
        public string CreatorName { get; set; } = string.Empty;

        [BsonElement("video_id")]
        [JsonPropertyName("video_id")]
        public int VideoId { get; set; }

        [BsonElement("game_id")]
        [JsonPropertyName("game_id")]
        public int GameId { get; set; }

        [BsonElement("language")]
        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;

        [BsonElement("title")]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("view_count")]
        [JsonPropertyName("view_count")]
        public int ViewCount { get; set; }

        [BsonElement("created_at")]
        [JsonPropertyName("created_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; }

        [BsonElement("thumbnail_url")]
        [JsonPropertyName("thumbnail_url")]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [BsonElement("duration")]
        [JsonPropertyName("duration")]
        public double Duration { get; set; }

        [BsonElement("vod_offset")]
        [JsonPropertyName("vod_offset")]
        public int VodOffset { get; set; }

        [BsonElement("is_featured")]
        [JsonPropertyName("is_featured")]
        public bool IsFeatured { get; set; }
    }
}