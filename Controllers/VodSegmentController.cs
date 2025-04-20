using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using Twitch.Shared.Dtos;
using TwitchClipService.Repositories;

namespace TwitchClipService.Controllers
{
    public class VodSegmentController(VodSegmentRepository vodSegmentRepository, VodSegmentRetriever vodSegmentRetriever) : TwitchControllerBase
    {
        private readonly VodSegmentRepository _vodSegmentRepository = vodSegmentRepository;
        private readonly VodSegmentRetriever _vodSegmentRetriever = vodSegmentRetriever;

        [HttpGet("vod-segment/clip-id/{clip_id}")]
        public async Task<IActionResult> GetVodSegmentWithClipId(string clip_id)
        {
            VodSegmentDto? vodSegmentDto = await _vodSegmentRepository.GetVodSegmentAsync(clip_id);

            if (vodSegmentDto == null)
            {
                return NotFound("No VOD segment found.");
            }

            return Ok(vodSegmentDto);
        }

        [HttpGet("vod-segments")]
        public async Task<IActionResult> GetVodSegments([FromQuery] string broadcasterName, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            List<VodSegmentDto> vodSegmentsDtos = await _vodSegmentRetriever.GetVodSegmentsPaginatedAsync(broadcasterName, page, pageSize);

            if (vodSegmentsDtos == null)
            {
                return NotFound("No VOD segments found.");
            }

            return Ok(vodSegmentsDtos);
        }
    }
}
