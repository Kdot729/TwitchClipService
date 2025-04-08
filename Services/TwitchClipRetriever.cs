using Twitch.Shared.Dtos;
using Twitch.Shared.Utilities;
using TwitchClipService.Dtos;

namespace TwitchClipService.Services
{
    public class TwitchClipRetriever(IHttpClientFactory httpClientFactory, TwitchRequestBuilder twitchRequestBuilder)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient();
        private readonly TwitchRequestBuilder _twitchRequestBuilder = twitchRequestBuilder;

        public async Task<List<ClipDto>> GetClipInfoAsync(string clipId)
        {
            var request = await _twitchRequestBuilder.CreateRequestAsync(HttpMethod.Get, $"clips?id={clipId}");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to retrieve clip info. Error: {error}");
            }

            var twitchClipResponse = await JsonSerializerUtility.DeserializeAsync<TwitchResponseDto<ClipDto>>(response.Content);

            if (twitchClipResponse == null || twitchClipResponse.Data == null)
                throw new Exception("No clip information found.");

            return twitchClipResponse.Data;
        }
    }
}