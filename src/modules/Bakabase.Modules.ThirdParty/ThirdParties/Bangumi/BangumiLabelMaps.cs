namespace Bakabase.Modules.ThirdParty.ThirdParties.Bangumi;

public static class BangumiLabelMaps
{
    // API 编号 → 规范英文标签
    // 注意：API 编号与 Models/BangumiSubjectType.cs 枚举值不同！
    // API: 1=Book, 2=Anime, 3=Music, 4=Game, 6=Real
    public static string? SubjectTypeLabelFromApi(int? apiType) => apiType switch
    {
        1 => "Book",
        2 => "Anime",
        3 => "Music",
        4 => "Game",
        6 => "Real",
        _ => null
    };

    // 收藏类型编号 → 标签（Inc.2 推送时反查用）
    public static string? CollectionTypeLabel(int type) => type switch
    {
        1 => "Wish",
        2 => "Collect",
        3 => "Doing",
        4 => "OnHold",
        5 => "Dropped",
        _ => null
    };

    // 反向映射（Inc.2 推送反查用）
    public static int? CollectionTypeFromLabel(string? label) => label switch
    {
        "Wish" => 1,
        "Collect" => 2,
        "Doing" => 3,
        "OnHold" => 4,
        "Dropped" => 5,
        _ => null
    };
}
