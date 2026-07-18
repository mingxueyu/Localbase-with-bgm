using Bakabase.Abstractions.Models.Db;

namespace Bakabase.Abstractions.Services;

public interface IBangumiCollectionService
{
    Task<List<BangumiCollectionDbModel>> GetAll();
    Task<BangumiCollectionDbModel?> GetBySubjectId(int subjectId);
    Task<List<BangumiCollectionDbModel>> GetBySubjectIds(IEnumerable<int> subjectIds);
    Task SyncFromApi(Func<int, int, Task>? onProgress = null, CancellationToken ct = default);
    Task PushCollection(int resourceId, CancellationToken ct = default);
    Task PushEpisodeProgress(int resourceId, List<int> episodeIds, string type, CancellationToken ct = default);
}
