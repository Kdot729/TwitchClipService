using System.Text.Json.Serialization;

namespace TwitchClipService.DTOs
{
    public class PaginationDTO
    {
        [JsonPropertyName("cursor")]
        public string Cursor { get; set; } = string.Empty;
    }
}
