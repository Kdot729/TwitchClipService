using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using Twitch.Shared.Entities;
using Twitch.Shared.Utilities.TypeConverter;

namespace TwitchClipService.Entities
{
    public class ClipEntity : PlaybackSegmentEntity
    {
        [BsonElement("url")]
        [JsonPropertyName("url")]
        public required string Url { get; set; }

        [BsonElement("embed_url")]
        [JsonPropertyName("embed_url")]
        public required string EmbedUrl { get; set; }

        [BsonElement("broadcaster_id")]
        [JsonPropertyName("broadcaster_id")]
        public int BroadcasterId { get; set; }

        [BsonElement("broadcaster_name")]
        [JsonPropertyName("broadcaster_name")]
        public required string BroadcasterName { get; set; }

        [BsonElement("creator_id")]
        [JsonPropertyName("creator_id")]
        public int CreatorId { get; set; }

        [BsonElement("creator_name")]
        [JsonPropertyName("creator_name")]
        public required string CreatorName { get; set; }

        [BsonElement("game_id")]
        [JsonPropertyName("game_id")]
        [JsonConverter(typeof(StringToNullableIntConverter))]
        public int? GameId { get; set; }

        [BsonElement("language")]
        [JsonPropertyName("language")]
        public required string Language { get; set; }

        [BsonElement("view_count")]
        [JsonPropertyName("view_count")]
        public int ViewCount { get; set; }

        [BsonElement("created_at")]
        [JsonPropertyName("created_at")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public required DateTime CreatedAt { get; set; }

        [BsonElement("thumbnail_url")]
        [JsonPropertyName("thumbnail_url")]
        public required string ThumbnailUrl { get; set; }

        [BsonElement("is_featured")]
        [JsonPropertyName("is_featured")]
        public bool IsFeatured { get; set; }
    }
}
