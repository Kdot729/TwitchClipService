namespace TwitchClipService.DTOs
{
    public class ClipsDTO
    {
        public required List<ClipDTO> Data { get; set; }
        public required PaginationDTO Pagination { get; set; }
    }
}
