using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Progress.Stability;

public partial class StabilityCard
{
    [Parameter]
    public double LatestRecoveryPercent { get; set; }

    [Parameter]
    public bool HasRecovery { get; set; }

    [Parameter]
    public double WeeklyChangePercent { get; set; }

    [Parameter]
    public bool HasWeeklyComparison { get; set; }

    public string RecoveryPercentText => HasRecovery
        ? LatestRecoveryPercent.ToString("P0", CultureInfo.CurrentCulture)
        : "--";

    public string WeeklyChangeText
    {
        get
        {
            if (!HasWeeklyComparison)
            {
                return "Not enough history yet to compare weeks.";
            }

            string direction = WeeklyChangePercent >= 0 ? "Up" : "Down";
            double magnitude = Math.Abs(WeeklyChangePercent);
            string percentText = magnitude.ToString("P0", CultureInfo.CurrentCulture);
            return $"{direction} {percentText} vs last week";
        }
    }
}
