namespace HistoryTimeline.Core;

/// <summary>Matches Wikidata's time precision codes.</summary>
public enum DatePrecision : byte
{
    Millennium = 6,
    Century    = 7,
    Decade     = 8,
    Year       = 9,
    Month      = 10,
    Day        = 11
}
