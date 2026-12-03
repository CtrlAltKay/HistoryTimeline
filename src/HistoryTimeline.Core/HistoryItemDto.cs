namespace HistoryTimeline.Core;

/// <summary>One item on the timeline. Years use astronomical numbering (1 BC = 0, 500 BC = -499).</summary>
public record HistoryItemDto(
    int Id,
    string WikidataQid,
    string Title,
    string? Summary,
    string ItemType,
    int StartYear,
    DatePrecision StartPrecision,
    int? EndYear,
    bool IsCirca,
    string? ImageUrl,
    string? WikipediaUrl);
