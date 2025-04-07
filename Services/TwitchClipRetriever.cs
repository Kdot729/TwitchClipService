using System.Net.Http.Headers;
using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;
using Twitch.Shared.Dtos;
using Twitch.Shared.Services;
using Twitch.Shared.Utilities;
using TwitchClipService.Dtos;

namespace TwitchClipService.Services
{
    public class TwitchClipRetriever(IHttpClientFactory httpClientFactory, TwitchAuthTokenRetriever twitchAuthTokenRetriever, IOptions<TwitchConfig> twitchConfig)
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient();
        private readonly TwitchAuthTokenRetriever _twitchAuthTokenRetriever = twitchAuthTokenRetriever;
        private readonly TwitchConfig _twitchConfig = twitchConfig.Value;

        public async Task<List<ClipDto>> GetClipInfoAsync(string clipId)
        {
            var token = await _twitchAuthTokenRetriever.GetAccessTokenAsync();

            var request = new HttpRequestMessage(HttpMethod.Get, $"{_twitchConfig.TwitchApiBaseUrl}/clips?id={clipId}");
            request.Headers.Add("Client-Id", _twitchConfig.ClientId);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to retrieve clip info. Error: {error}");
            }

            var twitchClipResponse = await JsonSerializerUtility.DeserializeAsync<TwitchResponseDto<ClipDto>>(response.Content);


            if (twitchClipResponse?.Data == null || !twitchClipResponse.Data.Any())
                throw new Exception("No clip information found.");

            return twitchClipResponse.Data.ToList();
        }
    }
}