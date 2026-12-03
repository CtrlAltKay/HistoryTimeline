namespace HistoryTimeline.Core;

public static class HistoricalDate
{
    /// <summary>Formats an astronomical year for display: -499 -> "500 BC", 33 -> "AD 33", 1066 -> "1066".</summary>
    public static string FormatYear(int astronomicalYear, bool isCirca = false)
    {
        string text = astronomicalYear switch
        {
            <= 0   => $"{1 - astronomicalYear} BC",
            < 1000 => $"AD {astronomicalYear}",
            _      => astronomicalYear.ToString()
        };
        return isCirca ? $"c. {text}" : text;
    }
}
