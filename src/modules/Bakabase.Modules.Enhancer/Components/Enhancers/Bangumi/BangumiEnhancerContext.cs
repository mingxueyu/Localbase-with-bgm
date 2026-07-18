using Bakabase.Modules.StandardValue.Models.Domain;

namespace Bakabase.Modules.Enhancer.Components.Enhancers.Bangumi
{
    public record BangumiEnhancerContext
    {
        public string? CoverPath { get; set; }
        public string? Introduction { get; set; }
        public string? Name { get; set; }
        public List<TagValue>? Tags { get; set; }
        public decimal? Rating { get; set; }
        public Dictionary<string, List<string>>? OtherPropertiesInLeftPanel { get; set; }

        // New fields from official API
        /// <summary>Chinese name from Bangumi API</summary>
        public string? ChineseName { get; set; }
        /// <summary>Bangumi subject ID (stable identifier)</summary>
        public int? BangumiSubjectId { get; set; }
        /// <summary>Bangumi subject type (1=book, 2=anime, 3=music, 4=game, 6=real)</summary>
        public int? SubjectType { get; set; }
        /// <summary>Total episode count</summary>
        public int? TotalEpisodes { get; set; }
        /// <summary>Air/publish date string</summary>
        public string? AirDate { get; set; }
        /// <summary>Rating rank position</summary>
        public int? Rank { get; set; }
        /// <summary>Collection statistics (wish, collect, doing, on_hold, dropped counts)</summary>
        public Dictionary<string, int>? CollectionStats { get; set; }
        /// <summary>NSFW flag</summary>
        public bool? Nsfw { get; set; }
    }
}
