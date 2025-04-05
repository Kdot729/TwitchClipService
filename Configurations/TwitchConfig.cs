namespace TwitchClipService.Configurations
{
    public class TwitchConfig
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public string RedirectUri { get; set; } = string.Empty;
        public string TwitchApiBaseUrl { get; set; } = string.Empty;
        public string AccessTokenEndpoint { get; set; } = string.Empty;

        public TwitchConfig() { }
    }
}
