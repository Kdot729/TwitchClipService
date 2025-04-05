using Microsoft.Extensions.Options;
using TwitchClipService.Configurations;

namespace TwitchClipService.Services
{
    public class ClipFileReader(IOptions<FileConfig> fileConfig)
    {
        private readonly FileConfig _fileConfig = fileConfig.Value;

        public List<string> GetClipIdsFromDirectory()
        {
            if (!Directory.Exists(_fileConfig.FilePath))
                throw new DirectoryNotFoundException("Videos directory not found.");

            return Directory.GetFiles(_fileConfig.FilePath, "*.mp4")
                            .Select(file => Path.GetFileNameWithoutExtension(file))
                            .ToList();
        }
    }
}
