using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Twitch.Shared.Interfaces;
using TwitchClipService.Entities;

namespace TwitchClipService.Models
{
    public class ClipModel: ClipEntity, IHasClipId
    {
        // Default document _id
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // Twitch clip id
        [BsonElement("clip_id")]
        public required string ClipId { get; set; }
    }
}
