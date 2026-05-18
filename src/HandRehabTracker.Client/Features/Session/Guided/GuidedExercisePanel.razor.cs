using HandRehabTracker.Client.Features.Session;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Guided;

public partial class GuidedExercisePanel
{
    [Parameter]
    public GuidedExerciseSettings Settings { get; set; }

    [Parameter]
    public EventCallback<GuidedExerciseSettings> SettingsChanged { get; set; }

    [Parameter]
    public IReadOnlyList<int> HoldSecondsOptions { get; set; } = Array.Empty<int>();

    [Parameter]
    public IReadOnlyList<int> RepGoalOptions { get; set; } = Array.Empty<int>();

    [Parameter]
    public bool IsTracking { get; set; }

    [Parameter]
    public bool IsGuidedTracking { get; set; }

    [Parameter]
    public bool IsCalibrating { get; set; }

    [Parameter]
    public bool HasSessionBaseline { get; set; }

    [Parameter]
    public string TargetHeadline { get; set; } = string.Empty;

    [Parameter]
    public string TargetDetail { get; set; } = string.Empty;

    [Parameter]
    public EventCallback StartGuided { get; set; }

    [Parameter]
    public EventCallback StopGuided { get; set; }

    public bool IsSettingsLocked => IsTracking || IsCalibrating;

    public bool IsFingerLocked => IsSettingsLocked || Settings.HandMode == GuidedHandMode.WholeHand;

    public bool IsStartDisabled => IsSettingsLocked || !HasSessionBaseline;

    public string StatusChipText => IsGuidedTracking ? "Guided Live" : "Guided Ready";

    private Task OnModeChanged(GuidedHandMode mode)
    {
        GuidedExerciseSettings updated = Settings with { HandMode = mode };
        return SettingsChanged.InvokeAsync(updated.Normalize());
    }

    private Task OnFingerChanged(FingerName finger)
    {
        GuidedExerciseSettings updated = Settings with { Finger = finger };
        return SettingsChanged.InvokeAsync(updated.Normalize());
    }

    private Task OnHoldSecondsChanged(int seconds)
    {
        GuidedExerciseSettings updated = Settings with { HoldSeconds = seconds };
        return SettingsChanged.InvokeAsync(updated.Normalize());
    }

    private Task OnRepGoalChanged(int reps)
    {
        GuidedExerciseSettings updated = Settings with { RepGoal = reps };
        return SettingsChanged.InvokeAsync(updated.Normalize());
    }

    private static string FormatSeconds(int value)
    {
        return $"{value}s";
    }
}
