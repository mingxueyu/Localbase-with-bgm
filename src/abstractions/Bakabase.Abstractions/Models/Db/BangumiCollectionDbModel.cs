namespace Bakabase.Abstractions.Models.Db;

public record BangumiCollectionDbModel
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    /// <summary>
    /// Raw API subject type number (1=Book, 2=Anime, 3=Music, 4=Game, 6=Real)
    /// </summary>
    public int SubjectType { get; set; }
    /// <summary>
    /// Collection type (1=Wish, 2=Collect, 3=Doing, 4=OnHold, 5=Dropped)
    /// </summary>
    public int CollectionType { get; set; }
    public int? Rate { get; set; }
    public string? Comment { get; set; }
    /// <summary>
    /// JSON array of tag strings
    /// </summary>
    public string? Tags { get; set; }
    public int? EpStatus { get; set; }
    public int? VolStatus { get; set; }
    /// <summary>
    /// JSON serialized episode collection statuses
    /// </summary>
    public string? EpisodeStatusesJson { get; set; }
    /// <summary>
    /// Original ISO datetime string from API
    /// </summary>
    public string? CollectionUpdatedAt { get; set; }
    public string? Name { get; set; }
    public string? NameCn { get; set; }
    public string? Summary { get; set; }
    public int? Eps { get; set; }
    /// <summary>
    /// Original date string from API (yyyy-MM-dd or yyyy-MM)
    /// </summary>
    public string? AirDate { get; set; }
    public int? Rank { get; set; }
    public string? CoverUrl { get; set; }
    public bool Nsfw { get; set; }
    public int? ResourceId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
