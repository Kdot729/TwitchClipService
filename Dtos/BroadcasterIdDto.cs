using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace TwitchClipService.Dtos
{
    public class BroadcasterIdDto
    {
        [BsonElement("broadcaster_id")]
        [JsonPropertyName("broadcaster_id")]
        public long BroadcasterId { get; set; }
    }
}
