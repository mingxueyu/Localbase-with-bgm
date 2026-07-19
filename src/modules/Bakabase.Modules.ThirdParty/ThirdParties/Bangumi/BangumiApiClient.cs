using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bakabase.Abstractions.Components.Configuration;
using Bakabase.Abstractions.Components.Network;
using Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models.Api;
using Microsoft.Extensions.Logging;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

/// <summary>
/// Client for the official Bangumi REST API (https://api.bgm.tv/v0/).
/// Uses Bearer token authentication via OAuth.
/// Methods follow https://bangumi.github.io/api/.
/// </summary>
public class BangumiApiClient : BakabaseHttpClient
{
    protected override string HttpClientName => InternalOptions.HttpClientNames.BangumiApi;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public BangumiApiClient(IHttpClientFactory httpClientFactory, ILoggerFactory loggerFactory)
        : base(httpClientFactory, loggerFactory)
    {
    }

    /// <summary>
    /// Creates a StringContent with JSON body and Content-Type "application/json"
    /// (without charset=utf-8). The Bangumi API CDN edge rejects charset on mutation
    /// endpoints (POST/PATCH to /v0/users/-/collections/*).
    /// </summary>
    private static StringContent CreateJsonContent<T>(T value)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        content.Headers.ContentType!.CharSet = null;
        return content;
    }

    #region Subjects (条目)

    /// <summary>
    /// Search subjects by keyword with optional type filters.
    /// POST /v0/search/subjects
    /// </summary>
    public async Task<PagedDto<SubjectSmallDto>?> SearchSubjects(string keyword, List<int>? subjectTypes = null,
        string? sort = null, SearchFilterDto? filter = null, int limit = 20, int offset = 0,
        CancellationToken ct = default)
    {
        var req = new SearchRequestDto
        {
            Keyword = keyword,
            Sort = sort,
            Filter = filter ?? new SearchFilterDto { Type = subjectTypes }
        };

        var query = $"?limit={limit}&offset={offset}";
        var content = CreateJsonContent(req);
        var rsp = await HttpClient.PostAsync($"/v0/search/subjects{query}", content, ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PagedDto<SubjectSmallDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get full subject details by ID.
    /// GET /v0/subjects/{subject_id}
    /// </summary>
    public async Task<SubjectDto?> GetSubject(int subjectId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/subjects/{subjectId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<SubjectDto>(JsonOptions, ct);
    }

    /// <summary>
    /// Get subject cover image bytes.
    /// GET /v0/subjects/{subject_id}/image?type={type}
    /// </summary>
    public async Task<byte[]?> GetSubjectImage(int subjectId, string type = "large", CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/subjects/{subjectId}/image?type={type}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadAsByteArrayAsync(ct);
    }

    /// <summary>
    /// Get persons (staff/VAs) associated with a subject.
    /// GET /v0/subjects/{subject_id}/persons
    /// </summary>
    public async Task<List<PersonDto>?> GetSubjectPersons(int subjectId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/subjects/{subjectId}/persons", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<PersonDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get characters associated with a subject.
    /// GET /v0/subjects/{subject_id}/characters
    /// </summary>
    public async Task<List<CharacterDto>?> GetSubjectCharacters(int subjectId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/subjects/{subjectId}/characters", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<CharacterDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get related subjects (prequels, sequels, side stories, etc.).
    /// GET /v0/subjects/{subject_id}/subjects
    /// </summary>
    public async Task<List<SubjectSmallDto>?> GetSubjectRelations(int subjectId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/subjects/{subjectId}/subjects", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<SubjectSmallDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Browse subjects with optional type filter.
    /// GET /v0/subjects?type={type}&limit={limit}&offset={offset}
    /// </summary>
    public async Task<PagedDto<SubjectSmallDto>?> BrowseSubjects(int? subjectType = null, int limit = 20, int offset = 0,
        CancellationToken ct = default)
    {
        var typeParam = subjectType.HasValue ? $"&type={subjectType.Value}" : "";
        var rsp = await HttpClient.GetAsync($"/v0/subjects?limit={limit}&offset={offset}{typeParam}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PagedDto<SubjectSmallDto>>(JsonOptions, ct);
    }

    #endregion

    #region Episodes (章节)

    /// <summary>
    /// Get episodes for a subject.
    /// GET /v0/episodes?subject_id={subject_id}&limit={limit}&offset={offset}
    /// </summary>
    public async Task<PagedDto<EpisodeDto>?> GetEpisodes(int subjectId, int limit = 100, int offset = 0,
        CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync(
            $"/v0/episodes?subject_id={subjectId}&limit={limit}&offset={offset}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PagedDto<EpisodeDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get single episode details.
    /// GET /v0/episodes/{episode_id}
    /// </summary>
    public async Task<EpisodeDto?> GetEpisode(int episodeId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/episodes/{episodeId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<EpisodeDto>(JsonOptions, ct);
    }

    #endregion

    #region Collections (收藏)

    /// <summary>
    /// Get user's collections. Uses "-" for the authenticated user.
    /// GET /v0/users/{username}/collections?subject_type={type}&limit={limit}&offset={offset}
    /// </summary>
    public async Task<PagedDto<CollectionDto>?> GetUserCollections(string username = "-", int? subjectType = null,
        int? collectionType = null, int limit = 50, int offset = 0, CancellationToken ct = default)
    {
        var typeParam = subjectType.HasValue ? $"&subject_type={subjectType.Value}" : "";
        var ctParam = collectionType.HasValue ? $"&type={collectionType.Value}" : "";
        var rsp = await HttpClient.GetAsync(
            $"/v0/users/{username}/collections?limit={limit}&offset={offset}{typeParam}{ctParam}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PagedDto<CollectionDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get a specific collection entry.
    /// GET /v0/users/{username}/collections/{subject_id}
    /// </summary>
    public async Task<CollectionDto?> GetCollection(string username, int subjectId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/users/{username}/collections/{subjectId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<CollectionDto>(JsonOptions, ct);
    }

    /// <summary>
    /// Create or update a collection entry for the authenticated user.
    /// POST /v0/users/-/collections/{subject_id}
    /// PATCH /v0/users/-/collections/{subject_id}
    /// </summary>
    public async Task SetCollection(int subjectId, CollectionPayload payload, bool isUpdate = false,
        CancellationToken ct = default)
    {
        var content = CreateJsonContent(payload);
        var url = $"/v0/users/-/collections/{subjectId}";
        if (isUpdate)
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, url) { Content = content };
            var rsp = await HttpClient.SendAsync(request, ct);
            rsp.EnsureSuccessStatusCode();
        }
        else
        {
            var rsp = await HttpClient.PostAsync(url, content, ct);
            rsp.EnsureSuccessStatusCode();
        }
    }

    /// <summary>
    /// Get episode collection status for a subject.
    /// GET /v0/users/-/collections/{subject_id}/episodes?offset={offset}&limit={limit}
    /// </summary>
    public async Task<PagedDto<UserEpisodeCollectionDto>?> GetEpisodeCollectionStatus(int subjectId,
        int limit = 100, int offset = 0, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync(
            $"/v0/users/-/collections/{subjectId}/episodes?limit={limit}&offset={offset}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PagedDto<UserEpisodeCollectionDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Update episode watch progress for a subject.
    /// PATCH /v0/users/-/collections/{subject_id}/episodes
    /// </summary>
    public async Task SetEpisodeProgress(int subjectId, int[] episodeIds, EpisodeCollectionType type,
        CancellationToken ct = default)
    {
        var payload = new { episode_id = episodeIds, type = (int)type };
        var content = CreateJsonContent(payload);
        var request = new HttpRequestMessage(HttpMethod.Patch,
            $"/v0/users/-/collections/{subjectId}/episodes")
        {
            Content = content
        };
        var rsp = await HttpClient.SendAsync(request, ct);
        rsp.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Get single episode collection status.
    /// GET /v0/users/-/collections/-/episodes/{episode_id}
    /// </summary>
    public async Task<UserEpisodeCollectionDto?> GetSingleEpisodeCollectionStatus(int episodeId,
        CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/users/-/collections/-/episodes/{episodeId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<UserEpisodeCollectionDto>(JsonOptions, ct);
    }

    #endregion

    #region Users (用户)

    /// <summary>
    /// Get the authenticated user's profile.
    /// GET /v0/me
    /// </summary>
    public async Task<UserDto?> GetMe(CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync("/v0/me", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<UserDto>(JsonOptions, ct);
    }

    /// <summary>
    /// Get a user's public profile.
    /// GET /v0/users/{username}
    /// </summary>
    public async Task<UserDto?> GetUser(string username, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/users/{username}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<UserDto>(JsonOptions, ct);
    }

    #endregion

    #region Calendar (每日放送)

    /// <summary>
    /// Get weekly calendar of anime broadcasts.
    /// GET /calendar
    /// </summary>
    public async Task<List<CalendarItemDto>?> GetCalendar(CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync("/calendar", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<CalendarItemDto>>(JsonOptions, ct);
    }

    #endregion

    #region Characters (角色)

    /// <summary>
    /// Get character details.
    /// GET /v0/characters/{character_id}
    /// </summary>
    public async Task<CharacterDto?> GetCharacter(int characterId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/characters/{characterId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<CharacterDto>(JsonOptions, ct);
    }

    /// <summary>
    /// Get character image.
    /// GET /v0/characters/{character_id}/image?type={type}
    /// </summary>
    public async Task<byte[]?> GetCharacterImage(int characterId, string type = "large",
        CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/characters/{characterId}/image?type={type}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadAsByteArrayAsync(ct);
    }

    /// <summary>
    /// Get subjects a character appears in.
    /// GET /v0/characters/{character_id}/subjects
    /// </summary>
    public async Task<List<SubjectSmallDto>?> GetCharacterSubjects(int characterId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/characters/{characterId}/subjects", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<SubjectSmallDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get persons (VAs) for a character.
    /// GET /v0/characters/{character_id}/persons
    /// </summary>
    public async Task<List<PersonSmallDto>?> GetCharacterPersons(int characterId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/characters/{characterId}/persons", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<PersonSmallDto>>(JsonOptions, ct);
    }

    #endregion

    #region Persons (人物)

    /// <summary>
    /// Get person details.
    /// GET /v0/persons/{person_id}
    /// </summary>
    public async Task<PersonDto?> GetPerson(int personId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/persons/{personId}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<PersonDto>(JsonOptions, ct);
    }

    /// <summary>
    /// Get person image.
    /// GET /v0/persons/{person_id}/image?type={type}
    /// </summary>
    public async Task<byte[]?> GetPersonImage(int personId, string type = "large", CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/persons/{personId}/image?type={type}", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadAsByteArrayAsync(ct);
    }

    /// <summary>
    /// Get subjects a person has worked on.
    /// GET /v0/persons/{person_id}/subjects
    /// </summary>
    public async Task<List<SubjectSmallDto>?> GetPersonSubjects(int personId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/persons/{personId}/subjects", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<SubjectSmallDto>>(JsonOptions, ct);
    }

    /// <summary>
    /// Get characters voiced/acted by a person.
    /// GET /v0/persons/{person_id}/characters
    /// </summary>
    public async Task<List<CharacterDto>?> GetPersonCharacters(int personId, CancellationToken ct = default)
    {
        var rsp = await HttpClient.GetAsync($"/v0/persons/{personId}/characters", ct);
        rsp.EnsureSuccessStatusCode();
        return await rsp.Content.ReadFromJsonAsync<List<CharacterDto>>(JsonOptions, ct);
    }

    #endregion
}

/// <summary>
/// Episode collection status for the authenticated user.
/// </summary>
public class UserEpisodeCollectionDto
{
    [JsonPropertyName("episode_id")]
    public int EpisodeId { get; set; }

    /// <summary>Episode collection type: 0=none, 1=wish, 2=watched, 3=dropped</summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }
}
