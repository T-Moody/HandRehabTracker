namespace HandRehabTracker.Client.Features.Session;

public static class ValidationConstants
{
    public const double DefaultTargetPercent = 0.8;
    public static readonly double[] TargetPercentOptions = [0.7, 0.75, 0.8, 0.85];
    public const int DefaultGuidedHoldSeconds = 3;
    public static readonly int[] GuidedHoldSecondsOptions = [2, 3, 5];
    public const int DefaultGuidedRepGoal = 10;
    public static readonly int[] GuidedRepGoalOptions = [5, 10, 15];
    public const FingerName DefaultGuidedFinger = FingerName.Index;
    public const int CalibrationDurationMs = 2500;
    public const int TrackingEmitIntervalMs = 120;
    public const int RepHoldMinimumMs = 300;
    public const double RepEnterThresholdRatio = 1.0;
    public const double RepExitThresholdRatio = 0.85;
    public const int ProgressTrendDays = 7;
    public const int ProgressComparisonDays = 7;
}
