using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using Twitch.Shared.Services;
using Twitch.Shared.Utilities;
using TwitchClipService.Configurations;
using TwitchClipService.Models;
using TwitchClipService.Repositories;
using TwitchClipService.Services;

namespace TwitchClipService
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.Configure<MongoConfig>(builder.Configuration.GetSection("MongoConfig"));
            builder.Services.Configure<TwitchConfig>(builder.Configuration.GetSection("TwitchConfig"));
            builder.Services.Configure<FileConfig>(builder.Configuration.GetSection("FileConfig"));

            builder.Services.AddSingleton<MongoClientProvider>();
            builder.Services.AddSingleton<CreatedAtIndexManager<ClipModel>>();
            builder.Services.AddSingleton<DocumentExistenceChecker<ClipModel>>();

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<TwitchAuthTokenRetriever>();
            builder.Services.AddScoped<ClipFileReader>();
            builder.Services.AddScoped<TwitchRequestBuilder>();
            builder.Services.AddScoped<TwitchClipRetriever>();
            builder.Services.AddScoped<ClipInsertion>();
            builder.Services.AddScoped<BroadcasterClipRepository>();
            builder.Services.AddScoped<VodSegmentRetriever>();
            builder.Services.AddScoped<VodSegmentRepository>();

            builder.Services.AddControllers();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var indexer = scope.ServiceProvider
                                   .GetRequiredService<CreatedAtIndexManager<ClipModel>>();
                await indexer.EnsureCreatedAtIndexAsync("created_at", "createdAt_index");
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            await app.RunAsync();
        }
    }
}
