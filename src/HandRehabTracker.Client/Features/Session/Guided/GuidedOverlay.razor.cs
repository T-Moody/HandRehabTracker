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
    public string StatusText { get; set; } = string.Empty;

    [Parameter]
    public string StatusDetail { get; set; } = string.Empty;

    [Parameter]
    public string TargetLine { get; set; } = string.Empty;

    [Parameter]
    public string TargetDetail { get; set; } = string.Empty;

    [Parameter]
    public string PrimaryCtaText { get; set; } = string.Empty;

    [Parameter]
    public bool IsPrimaryCtaDisabled { get; set; }

    [Parameter]
    public EventCallback PrimaryCta { get; set; }

    [Parameter]
    public bool ShowSecondaryCta { get; set; }

    [Parameter]
    public string SecondaryCtaText { get; set; } = string.Empty;

    [Parameter]
    public EventCallback SecondaryCta { get; set; }

    [Parameter]
    public bool IsCalibrating { get; set; }

    [Parameter]
    public double CalibrationProgress { get; set; }

    public string ModeText => Settings.HandMode == GuidedHandMode.WholeHand
        ? "Whole hand"
        : $"{Settings.Finger} finger";

    public string HoldText => FormatHoldDuration(Snapshot.CurrentHold);

    public string HoldGoalText => $"{Settings.HoldSeconds}s";

    public string RepText => $"{Snapshot.RepCount}/{Settings.RepGoal}";

    public string HoldProgressStyle => $"--progress: {HoldProgressPercent}%";

    public string RepProgressStyle => $"--progress: {RepProgressPercent}%";

    public string CalibrationProgressStyle => $"--progress: {CalibrationProgressPercent}%";

    private string HoldProgressPercent => (Snapshot.HoldProgress * 100)
        .ToString("0", CultureInfo.InvariantCulture);

    private string RepProgressPercent => (Snapshot.RepProgress * 100)
        .ToString("0", CultureInfo.InvariantCulture);

    private string CalibrationProgressPercent => Math.Clamp(CalibrationProgress * 100, 0, 100)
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
