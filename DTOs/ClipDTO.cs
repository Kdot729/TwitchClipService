using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using TwitchClipService.Shared;

namespace TwitchClipService.DTOs
{
    public class ClipDTO: ClipBase
    {
        [BsonElement("id")]
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}
