using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using TwitchClipService.Shared;

namespace TwitchClipService.Models
{
    public class ClipModel: ClipBase
    {
        // Default document _id
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // Twitch clip id
        [BsonElement("twitchId")]
        [JsonPropertyName("twitchId")]
        public required string TwitchId { get; set; }
    }
}
