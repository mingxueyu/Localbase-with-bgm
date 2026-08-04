using Bakabase.Abstractions.Components.Configuration;
using Bakabase.Abstractions.Components.FileSystem;
using Bakabase.Abstractions.Models.Domain;
using Bakabase.Abstractions.Models.Domain.Constants;
using Bakabase.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.DLsite;

public class DLsiteCoverProvider : ICoverProvider
{
    private readonly IResourceSourceLinkService _sourceLinkService;
    private readonly ILogger<DLsiteCoverProvider> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IFileManager _fileManager;

    public DLsiteCoverProvider(
        IResourceSourceLinkService sourceLinkService,
        ILogger<DLsiteCoverProvider> logger,
        IHttpClientFactory httpClientFactory,
        IFileManager fileManager)
    {
        _sourceLinkService = sourceLinkService;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _fileManager = fileManager;
    }

    public DataOrigin Origin => DataOrigin.DLsite;
    public int Priority => 10;

    public bool AppliesTo(Resource resource)
    {
        return resource.SourceLinks?.Any(l => l.Source == ResourceSource.DLsite) == true;
    }

    public DataStatus GetStatus(Resource resource)
    {
        var link = resource.SourceLinks?.FirstOrDefault(l => l.Source == ResourceSource.DLsite);
        if (link == null) return DataStatus.Ready;
        if (link.LocalCoverPaths is { Count: > 0 }) return DataStatus.Ready;
        if (link.CoverUrls is { Count: > 0 })
        {
            if (link.CoverDownloadFailedAt.HasValue &&
                (DateTime.Now - link.CoverDownloadFailedAt.Value).TotalHours < 24)
                return DataStatus.Failed;
            return DataStatus.NotStarted;
        }
        return DataStatus.Ready;
    }

    public async Task<List<string>?> GetCoversAsync(Resource resource, CancellationToken ct)
    {
        var dlsiteLink = resource.SourceLinks?.FirstOrDefault(l => l.Source == ResourceSource.DLsite);
        if (dlsiteLink?.LocalCoverPaths is { Count: > 0 })
        {
            return dlsiteLink.LocalCoverPaths;
        }

        return await DownloadCoversAsync(dlsiteLink!, ct);
    }

    private const int MaxConcurrentDownloads = 8;

    private async Task<List<string>?> DownloadCoversAsync(ResourceSourceLink link, CancellationToken ct)
    {
        if (link.CoverUrls is not { Count: > 0 }) return null;

        var coverDir = _fileManager.GetSourceCoverDir(link.Source.ToString(), link.ResourceId);
        Directory.CreateDirectory(coverDir);

        var httpClient = _httpClientFactory.CreateClient(InternalOptions.HttpClientNames.DLsite);
        using var semaphore = new SemaphoreSlim(MaxConcurrentDownloads);
        var downloads = await Task.WhenAll(link.CoverUrls.Select((url, i) =>
            DownloadCoverAsync(httpClient, url, i, coverDir, semaphore, ct)));
        var localPaths = downloads.Where(p => p.Path != null)
            .OrderBy(p => p.Index)
            .Select(p => p.Path!)
            .ToList();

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

    private async Task<(int Index, string? Path)> DownloadCoverAsync(HttpClient httpClient, string url, int index,
        string coverDir, SemaphoreSlim semaphore, CancellationToken ct)
    {
        await semaphore.WaitAsync(ct);
        try
        {
            var imageData = await httpClient.GetByteArrayAsync(url, ct);
            var ext = Path.GetExtension(new Uri(url).AbsolutePath);
            if (string.IsNullOrEmpty(ext)) ext = ".jpg";
            var localPath = Path.Combine(coverDir, $"{index}{ext}");
            await File.WriteAllBytesAsync(localPath, imageData, ct);
            return (index, localPath);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to download cover from {Url}", url);
            return (index, null);
        }
        finally
        {
            semaphore.Release();
        }
    }

    public async Task InvalidateAsync(int resourceId)
    {
        await _sourceLinkService.ClearLocalCoverPaths(resourceId, ResourceSource.DLsite);
    }
}
