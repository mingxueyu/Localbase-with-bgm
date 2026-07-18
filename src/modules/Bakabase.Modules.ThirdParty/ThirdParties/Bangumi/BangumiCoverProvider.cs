using System.Net;
using Bakabase.Abstractions.Components.Configuration;
using Bakabase.Abstractions.Components.FileSystem;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

public class BangumiCoverProvider : ICoverProvider
{
    private readonly IResourceSourceLinkService _sourceLinkService;
    private readonly ILogger<BangumiCoverProvider> _logger;
    private readonly IBangumiCollectionService _bangumiCollectionService;
    private readonly IFileManager _fileManager;
    private readonly IHttpClientFactory _httpClientFactory;

    public BangumiCoverProvider(
        IResourceSourceLinkService sourceLinkService,
        ILogger<BangumiCoverProvider> logger,
        IBangumiCollectionService bangumiCollectionService,
        IFileManager fileManager,
        IHttpClientFactory httpClientFactory)
    {
        _sourceLinkService = sourceLinkService;
        _logger = logger;
        _bangumiCollectionService = bangumiCollectionService;
        _fileManager = fileManager;
        _httpClientFactory = httpClientFactory;
    }

    public DataOrigin Origin => DataOrigin.Bangumi;
    public int Priority => 10;

    public bool AppliesTo(Resource resource)
    {
        return resource.SourceLinks?.Any(l => l.Source == ResourceSource.Bangumi) == true;
    }

    public DataStatus GetStatus(Resource resource)
    {
        var link = resource.SourceLinks?.FirstOrDefault(l => l.Source == ResourceSource.Bangumi);
        if (link == null) return DataStatus.Ready;
        if (link.LocalCoverPaths is { Count: > 0 }) return DataStatus.Ready;
        if (link.CoverUrls is { Count: > 0 })
        {
            if (link.CoverDownloadFailedAt.HasValue &&
                (DateTime.Now - link.CoverDownloadFailedAt.Value).TotalHours < 24)
                return DataStatus.Failed;
            return DataStatus.NotStarted;
        }
        if (link.CoverDownloadFailedAt.HasValue) return DataStatus.Ready;
        if (!string.IsNullOrEmpty(link.SourceKey)) return DataStatus.NotStarted;
        return DataStatus.Ready;
    }

    public async Task<List<string>?> GetCoversAsync(Resource resource, CancellationToken ct)
    {
        var link = resource.SourceLinks?.FirstOrDefault(l => l.Source == ResourceSource.Bangumi);
        if (link?.LocalCoverPaths is { Count: > 0 })
        {
            return link.LocalCoverPaths;
        }

        return await DownloadCoversAsync(link!, ct);
    }

    private async Task<List<string>?> DownloadCoversAsync(ResourceSourceLink link, CancellationToken ct)
    {
        // If no cover URLs but we have a subjectId, try to fetch from cache/API
        if (link.CoverUrls is not { Count: > 0 })
        {
            if (int.TryParse(link.SourceKey, out var subjectId))
            {
                var entry = await _bangumiCollectionService.GetBySubjectId(subjectId);
                var coverUrl = entry?.CoverUrl;
                if (!string.IsNullOrEmpty(coverUrl))
                {
                    link.CoverUrls = [coverUrl];
                }
                else
                {
                    link.CoverDownloadFailedAt = DateTime.Now;
                    await _sourceLinkService.Update(link);
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        var coverDir = _fileManager.GetSourceCoverDir(link.Source.ToString(), link.ResourceId);
        Directory.CreateDirectory(coverDir);

        var localPaths = new List<string>();
        var httpClient = _httpClientFactory.CreateClient(InternalOptions.HttpClientNames.Bangumi);
        for (var i = 0; i < link.CoverUrls.Count; i++)
        {
            var url = link.CoverUrls[i];
            try
            {
                var imageData = await httpClient.GetByteArrayAsync(url, ct);
                if (imageData.Length == 0) continue;
                var ext = Path.GetExtension(new Uri(url).AbsolutePath);
                if (string.IsNullOrEmpty(ext)) ext = ".jpg";
                var localPath = Path.Combine(coverDir, $"{i}{ext}");
                await File.WriteAllBytesAsync(localPath, imageData, ct);
                localPaths.Add(localPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to download Bangumi cover from {Url}", url);
            }
        }

        if (localPaths.Count > 0)
        {
            link.LocalCoverPaths = localPaths;
            link.CoverDownloadFailedAt = null;
            await _sourceLinkService.Update(link);
            return localPaths;
        }
        else
        {
            link.CoverDownloadFailedAt = DateTime.Now;
            await _sourceLinkService.Update(link);
            return null;
        }
    }

    public async Task InvalidateAsync(int resourceId)
    {
        await _sourceLinkService.ClearLocalCoverPaths(resourceId, ResourceSource.Bangumi);
    }
}
