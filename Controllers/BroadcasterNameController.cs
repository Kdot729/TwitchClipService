using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipService.Repositories;

namespace TwitchClipService.Controllers
{
    public class BroadcasterNameController(BroadcasterClipRepository broadcasterClipRepository) : TwitchControllerBase
    {
        private readonly BroadcasterClipRepository _broadcasterClipRepository = broadcasterClipRepository;

        [HttpGet("broadcaster-name/{broadcasterName}")]
        public async Task<IActionResult> GetBroadcasterIdWithBroadcasterName(string broadcasterName)
        {
            var result = await _broadcasterClipRepository.GetBroadcasterIdAsync(broadcasterName);

            if (result == null)
                return NotFound($"No broadcaster_id found for broadcaster_name: {broadcasterName}");

            return Ok(result);
        }
    }
}
