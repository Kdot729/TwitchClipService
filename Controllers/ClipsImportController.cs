using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipService.Dtos;
using TwitchClipService.Repositories;
using TwitchClipService.Services;

namespace TwitchClipService.Controllers
{
    public class ClipsImportController(ClipFileReader clipFileReader, TwitchClipRetriever twitchClipRetriever, ClipInsertion clipInsertion) : TwitchControllerBase
    {
        private readonly ClipFileReader _clipFileReader = clipFileReader;
        private readonly TwitchClipRetriever _twitchClipRetriever = twitchClipRetriever;
        private readonly ClipInsertion _clipInsertion = clipInsertion;

        [HttpGet("clips/import")]
        public async Task<IActionResult> ImportClips()
        {
            try
            {
                List<string> clipIds = _clipFileReader.GetClipIdsFromDirectory();

                foreach (var clipId in clipIds)
                {
                    List<ClipDto> clips = await _twitchClipRetriever.GetClipInfoAsync(clipId);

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
