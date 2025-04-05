using TwitchClipService.Configurations;
using TwitchClipService.Repositories;
using TwitchClipService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoConfig>(builder.Configuration.GetSection("MongoConfig"));
builder.Services.Configure<TwitchConfig>(builder.Configuration.GetSection("TwitchConfig"));
builder.Services.Configure<FileConfig>(builder.Configuration.GetSection("FileConfig"));

builder.Services.AddSingleton<MongoClientProvider>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<TwitchAuthTokenRetriever>();
builder.Services.AddScoped<ClipFileReader>();
builder.Services.AddScoped<TwitchClipRetriever>();
builder.Services.AddScoped<ClipInsertion>();
builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
