namespace HandRehabTracker.Client.Features.Session;

public static class ValidationConstants
{
    public const double DefaultTargetPercent = 0.8;
    public static readonly double[] TargetPercentOptions = [0.7, 0.75, 0.8, 0.85];
    public const int CalibrationDurationMs = 2500;
    public const int TrackingEmitIntervalMs = 120;
}
