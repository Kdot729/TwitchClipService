using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;
using Twitch.Shared.Repositories;
using TwitchClipService.Models;

namespace TwitchClipService.Repositories
{
    public class ClipInsertion(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig, DocumentExistenceChecker<ClipModel> documentExistenceChecker)
    {
        private readonly IMongoCollection<ClipModel> _clipsCollection = mongoClientProvider.GetTypedCollection<ClipModel>(mongoConfig.Value.CollectionName);
        private readonly DocumentExistenceChecker<ClipModel> _documentExistenceChecker = documentExistenceChecker;

        public async Task<bool> InsertClipAsync(ClipModel clipModel)
        {
            bool documentExists = await _documentExistenceChecker.DocumentExistsAsync(clip => clip.ClipId, clipModel.ClipId);

            if (documentExists)
            {
                return false;
            }

            await _clipsCollection.InsertOneAsync(clipModel);

            return true;
        }
    }
}
