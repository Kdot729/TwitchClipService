using Microsoft.AspNetCore.Mvc;
using TwitchClipService.Repositories;
using TwitchClipService.Services;

namespace TwitchClipService.Controllers
{
    [ApiController]
    [Route("api/twitch")]
    public class ClipsController(TwitchClipRetriever twitchClipRetriever,
    ClipInsertion clipInsertion, ClipFileReader clipFileReader, BroadcasterClipRepository broadcasterClipRepository, VodSegmentRepository vodSegmentRepository): ControllerBase
    {
        private readonly TwitchClipRetriever _twitchClipRetriever = twitchClipRetriever;
        private readonly ClipInsertion _clipInsertion = clipInsertion;

        private readonly ClipFileReader _clipFileReader = clipFileReader;

        private readonly BroadcasterClipRepository _broadcasterClipRepository = broadcasterClipRepository;
        private readonly VodSegmentRepository _vodSegmentRepository = vodSegmentRepository;

        [HttpGet("[controller]/import")]
        public async Task<IActionResult> ImportClips()
        {
            try
            {
                var clipIds = _clipFileReader.GetClipIdsFromDirectory();

                foreach (var clipId in clipIds)
                {
                    var clips = await _twitchClipRetriever.GetClipInfoAsync(clipId);

                    foreach (var clip in clips)
                    {
                        await _clipInsertion.InsertClipAsync(clip);
                    }
                }

                return Ok("Clips imported and inserted into MongoDB successfully.");
            }
            catch (DirectoryNotFoundException error)
            {
                return NotFound(error.Message);
            }
            catch (Exception error)
            {
                return StatusCode(500, error.Message);
            }
        }

        [HttpGet("broadcaster-name/{broadcasterName}")]
        public async Task<IActionResult> GetBroadcasterId(string broadcasterName)
        {
            var result = await _broadcasterClipRepository.GetBroadcasterIdAsync(broadcasterName);

            if (result == null)
                return NotFound($"No broadcaster_id found for broadcaster_name: {broadcasterName}");

            return Ok(result);
        }

        [HttpGet("vod-segment/clip-id/{clip_id}")]
        public async Task<IActionResult> GetVodSegment(string clip_id)
        {
            var vodSegmentDto = await _vodSegmentRepository.GetVodSegmentAsync(clip_id);

            if (vodSegmentDto == null)
            {
                return NotFound("No VOD segment found.");
            }

            return Ok(vodSegmentDto);
        }
    }
}
