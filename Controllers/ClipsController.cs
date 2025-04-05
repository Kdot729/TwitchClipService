using Microsoft.AspNetCore.Mvc;
using TwitchClipService.Repositories;
using TwitchClipService.Services;

namespace TwitchClipService.Controllers
{
    [ApiController]
    [Route("api/twitch")]
    public class ClipsController(TwitchClipRetriever twitchClipRetriever,
    ClipInsertion clipInsertion, ClipFileReader clipFileReader): ControllerBase
    {
        private readonly TwitchClipRetriever _twitchClipRetriever = twitchClipRetriever;
        private readonly ClipInsertion _clipInsertion = clipInsertion;

        private readonly ClipFileReader _clipFileReader = clipFileReader;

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
    }
}