namespace HandRehabTracker.Client.Features.Progress;

public readonly record struct ProgressTrendPoint(DateOnly Date, double RecoveryPercent, bool HasData);

public readonly record struct ProgressSnapshot(
    IReadOnlyList<ProgressTrendPoint> Trend,
    int CurrentStreakDays,
    int SessionsThisWeek,
    double WeeklyChangePercent,
    bool HasWeeklyComparison,
    double LatestRecoveryPercent,
    bool HasRecovery,
    double BestRecoveryPercent,
    TimeSpan BestMaxHold,
    int BestRepCount,
    bool HasPersonalBest)
{
    public static ProgressSnapshot Empty => new(
        [],
        0,
        0,
        0,
        false,
        0,
        false,
        0,
        TimeSpan.Zero,
        0,
        false);
}
