using Bakabase.Modules.StandardValue.Models.Domain;

namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi.Models;

public record BangumiDetail()
{
    public string? CoverUrl { get; set; }
    public string? Introduction { get; set; }
    public string? Name { get; set; }
    public List<TagValue>? Tags { get; set; }
    public decimal? Rating { get; set; }
    public Dictionary<string, List<string>>? OtherPropertiesInLeftPanel { get; set; }

    // Fields from official Bangumi API
    public string? ChineseName { get; set; }
    public int? BangumiSubjectId { get; set; }
    public int? SubjectType { get; set; }
    public int? TotalEpisodes { get; set; }
    public string? AirDate { get; set; }
    public int? Rank { get; set; }
    public Dictionary<string, int>? CollectionStats { get; set; }
    public bool? Nsfw { get; set; }
}