using System.Text.Json.Serialization;

namespace TwitchClipService.DTOs
{
    public class AccessTokenDTO
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; set; }
    }
}