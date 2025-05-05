using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipService.Dtos;
using TwitchClipService.Models;
using TwitchClipService.Repositories;
using TwitchClipService.Services;
using TwitchClipService.Utilities;

namespace TwitchClipService.Controllers
{
    public class ClipsImportController(ClipFileReader clipFileReader, TwitchClipRetriever twitchClipRetriever, ClipInsertion clipInsertion) : TwitchControllerBase
    {
        private readonly ClipFileReader _clipFileReader = clipFileReader;
        private readonly TwitchClipRetriever _twitchClipRetriever = twitchClipRetriever;
        private readonly ClipInsertion _clipInsertion = clipInsertion;
        private readonly ParallelOptions _parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount
        };

        [HttpGet("clips/import")]
        public async Task<IActionResult> ImportClips()
        {
            try
            {
                List<string> clipIds = _clipFileReader.GetClipIdsFromDirectory();
                bool anyClipsInserted = false;

                await Parallel.ForEachAsync(clipIds, _parallelOptions, async (clipId, _) =>
                {
                    List<ClipDto> ClipDtos = await _twitchClipRetriever.GetClipInfoAsync(clipId);

                    foreach (ClipDto clipDto in ClipDtos)
                    {
                        ClipModel clipModel = ClipMapper.DtoToModel(clipDto);

                        if (await _clipInsertion.InsertClipAsync(clipModel))
                        {
                            anyClipsInserted = true;
                        }
                    }
                });

                return Ok(anyClipsInserted
                    ? "Clips successfully inserted."
                    : "Clips were already present.");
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
