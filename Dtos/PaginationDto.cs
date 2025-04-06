using System.Text.Json.Serialization;

namespace TwitchClipService.Dtos
{
    public class PaginationDto
    {
        [JsonPropertyName("pagination")]
        public Dictionary<string, object>? Pagination { get; set; }
    }
}
