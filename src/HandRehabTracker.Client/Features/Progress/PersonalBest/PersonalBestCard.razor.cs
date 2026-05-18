using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Progress.PersonalBest;

public partial class PersonalBestCard
{
    [Parameter]
    public double BestRecoveryPercent { get; set; }

    [Parameter]
    public TimeSpan BestMaxHold { get; set; }

    [Parameter]
    public int BestRepCount { get; set; }

    [Parameter]
    public bool HasPersonalBest { get; set; }

    public string BestRecoveryText => BestRecoveryPercent.ToString("P0", CultureInfo.CurrentCulture);

    public string BestMaxHoldText => FormatHoldDuration(BestMaxHold);

    public string BestRepCountText => BestRepCount.ToString(CultureInfo.InvariantCulture);

    private static string FormatHoldDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            return "0.0s";
        }

        if (duration.TotalSeconds < 60)
        {
            double secondsValue = Math.Round(duration.TotalSeconds, 1, MidpointRounding.AwayFromZero);
            string secondsText = secondsValue.ToString("0.0", CultureInfo.InvariantCulture);
            return $"{secondsText}s";
        }

        int totalSeconds = (int)Math.Round(duration.TotalSeconds, MidpointRounding.AwayFromZero);
        int minutes = totalSeconds / 60;
        int remainingSeconds = totalSeconds % 60;
        return string.Format(CultureInfo.InvariantCulture, "{0}:{1:D2}", minutes, remainingSeconds);
    }
}
