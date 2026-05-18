using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Guided;

public partial class GuidedOverlay
{
    [Parameter]
    public GuidedExerciseSnapshot Snapshot { get; set; }

    [Parameter]
    public GuidedExerciseSettings Settings { get; set; }

    [Parameter]
    public string TargetLine { get; set; } = string.Empty;

    [Parameter]
    public string TargetDetail { get; set; } = string.Empty;

    public string ModeText => Settings.HandMode == GuidedHandMode.WholeHand
        ? "Whole hand"
        : $"{Settings.Finger} finger";

    public string HoldText => FormatHoldDuration(Snapshot.CurrentHold);

    public string HoldGoalText => $"{Settings.HoldSeconds}s";

    public string RepText => $"{Snapshot.RepCount}/{Settings.RepGoal}";

    public string HoldProgressStyle => $"--progress: {HoldProgressPercent}%";

    public string RepProgressStyle => $"--progress: {RepProgressPercent}%";

    private string HoldProgressPercent => (Snapshot.HoldProgress * 100)
        .ToString("0", CultureInfo.InvariantCulture);

    private string RepProgressPercent => (Snapshot.RepProgress * 100)
        .ToString("0", CultureInfo.InvariantCulture);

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
