using System.Text.Json.Serialization;

namespace TwitchClipService.DTOs
{
    public class PaginationDTO
    {
        [JsonPropertyName("pagination")]
        public Dictionary<string, object>? Pagination { get; set; }
    }
}
