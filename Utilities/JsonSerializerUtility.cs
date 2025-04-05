namespace TwitchClipService.Utilities
{
    public static class JsonSerializerUtility
    {
        public static async Task<Model> DeserializeAsync<Model>(HttpContent content)
        {
            return await content.ReadFromJsonAsync<Model>()
                ?? throw new Exception("Deserialization returned null.");
        }
    }
}
