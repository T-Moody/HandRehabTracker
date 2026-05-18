using System.Globalization;
using HandRehabTracker.Client.Features.Session;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Guided;

public partial class GuidedSummaryCard
{
    [Parameter]
    public GuidedSessionSummary Summary { get; set; }

    public string ModeText => Summary.Settings.HandMode == GuidedHandMode.WholeHand
        ? "Whole hand"
        : $"{Summary.Settings.Finger} finger";

    public string HeadlineText => $"{Summary.RepCount} reps | {FormatSessionDuration(Summary.Duration)} | max hold {FormatHoldDuration(Summary.MaxHold)}";

    public string DetailText => $"{Summary.EndedAtUtc.ToLocalTime():g} | hold goal {Summary.Settings.HoldSeconds}s | rep goal {Summary.Settings.RepGoal}";

    public string TargetHeadline => $"Targets @ {Summary.TargetPercent:P0}";

    public string TargetDetail => BuildTargetDetail();

    private string BuildTargetDetail()
    {
        if (Summary.Settings.HandMode == GuidedHandMode.WholeHand)
        {
            string[] lines =
            [
                FormatFingerLine("Thumb", Summary.TargetAngles.Thumb),
                FormatFingerLine("Index", Summary.TargetAngles.Index),
                FormatFingerLine("Middle", Summary.TargetAngles.Middle),
                FormatFingerLine("Ring", Summary.TargetAngles.Ring),
                FormatFingerLine("Pinky", Summary.TargetAngles.Pinky)
            ];

            return string.Join(" | ", lines);
        }

        JointAngles target = Summary.TargetAngles.GetFinger(Summary.Settings.Finger);
        return $"{Summary.Settings.Finger} {FormatJointAnglesVerbose(target)}";
    }

    private static string FormatFingerLine(string label, JointAngles angles)
    {
        return $"{label} {FormatAnglesCompact(angles)}";
    }

    private static string FormatAnglesCompact(JointAngles angles)
    {
        string mcp = FormatAngleValue(angles.Mcp);
        string pip = FormatAngleValue(angles.Pip);
        string dip = FormatAngleValue(angles.Dip);
        return $"{mcp}/{pip}/{dip} deg";
    }

    private static string FormatJointAnglesVerbose(JointAngles angles)
    {
        string mcp = FormatAngleValue(angles.Mcp);
        string pip = FormatAngleValue(angles.Pip);
        string dip = FormatAngleValue(angles.Dip);
        return $"MCP {mcp} / PIP {pip} / DIP {dip} deg";
    }

    private static string FormatAngleValue(double value)
    {
        return value <= 0
            ? "--"
            : Math.Round(value).ToString(CultureInfo.InvariantCulture);
    }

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
