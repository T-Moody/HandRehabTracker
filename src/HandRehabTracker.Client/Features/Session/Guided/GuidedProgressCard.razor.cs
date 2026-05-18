using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Guided;

public partial class GuidedProgressCard
{
    [Parameter]
    public GuidedExerciseSnapshot Snapshot { get; set; }

    [Parameter]
    public GuidedExerciseSettings Settings { get; set; }

    [Parameter]
    public bool IsGuidedTracking { get; set; }

    public string RepText => $"{Snapshot.RepCount}/{Settings.RepGoal}";

    public string RepGoalText => $"Goal {Settings.RepGoal} reps";

    public string HoldText => FormatHoldDuration(Snapshot.CurrentHold);

    public string HoldGoalText => $"Goal {Settings.HoldSeconds}s";

    public string MaxHoldText => FormatHoldDuration(Snapshot.MaxHold);

    public string ElapsedText => FormatSessionDuration(Snapshot.SessionElapsed);

    public string StatusChipText => Snapshot.IsComplete
        ? "Completed"
        : IsGuidedTracking
            ? "Active"
            : "Paused";

    public double RepProgressPercent => Snapshot.RepProgress * 100;

    public double HoldProgressPercent => Snapshot.HoldProgress * 100;

    private static string FormatHoldDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            return "0.0s";
        }

        if (duration.TotalSeconds < 60)
        {
            double seconds = Math.Round(duration.TotalSeconds, 1, MidpointRounding.AwayFromZero);
            string secondsText = seconds.ToString("0.0", CultureInfo.InvariantCulture);
            return $"{secondsText}s";
        }

        return FormatSessionDuration(duration);
    }

    private static string FormatSessionDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            return "0:00";
        }

        int totalSeconds = (int)Math.Round(duration.TotalSeconds, MidpointRounding.AwayFromZero);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return string.Format(CultureInfo.InvariantCulture, "{0}:{1:D2}", minutes, seconds);
    }
}
