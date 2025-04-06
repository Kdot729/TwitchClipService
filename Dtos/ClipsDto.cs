namespace TwitchClipService.Dtos
{
    public class ClipsDto
    {
        public required List<ClipDto> Data { get; set; }
        public required PaginationDto Pagination { get; set; }
    }
}
