using System.Text.Json.Serialization;
using TwitchClipService.Entities;

namespace TwitchClipService.Dtos
{
    public class ClipDto: ClipEntity
    {
        // clip id which is id in Twitch's response
        [JsonPropertyName("id")]
        public required string Id { get; set; }
    }
}
