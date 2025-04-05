using System.Text.Json.Serialization;

namespace TwitchClipService.DTOs
{
    public class AccessTokenDTO
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;
    }
}