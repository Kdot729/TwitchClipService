using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TwitchClipService.Entities;
using TwitchClipService.Interfaces;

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
