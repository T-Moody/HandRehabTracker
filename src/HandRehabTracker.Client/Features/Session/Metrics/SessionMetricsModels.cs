using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public readonly record struct SessionMetricsSummary(
    SessionId Id,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset EndedAtUtc,
    TimeSpan Duration,
    int RepCount,
    TimeSpan MaxHold,
    JointAngles MaxBend);

public readonly record struct SessionMetricsSnapshot(
    int RepCount,
    TimeSpan CurrentHold,
    TimeSpan SessionElapsed,
    JointAngles MaxBend,
    TimeSpan MaxHold)
{
    public static SessionMetricsSnapshot Empty => new(0, TimeSpan.Zero, TimeSpan.Zero, JointAngles.Empty, TimeSpan.Zero);
}

public readonly record struct SessionMetricsStorageRecord(
    string Id,
    long StartedAtUtcMs,
    long EndedAtUtcMs,
    long DurationMs,
    int RepCount,
    long MaxHoldMs,
    double MaxMcp,
    double MaxPip,
    double MaxDip)
{
    public static SessionMetricsStorageRecord FromSummary(SessionMetricsSummary summary)
    {
        return new SessionMetricsStorageRecord(
            summary.Id.ToStorageString(),
            summary.StartedAtUtc.ToUnixTimeMilliseconds(),
            summary.EndedAtUtc.ToUnixTimeMilliseconds(),
            (long)summary.Duration.TotalMilliseconds,
            summary.RepCount,
            (long)summary.MaxHold.TotalMilliseconds,
            summary.MaxBend.Mcp,
            summary.MaxBend.Pip,
            summary.MaxBend.Dip);
    }

    public SessionMetricsSummary ToSummary()
    {
        SessionId sessionId = SessionId.FromStorageString(Id);
        DateTimeOffset startedAt = DateTimeOffset.FromUnixTimeMilliseconds(StartedAtUtcMs);
        DateTimeOffset endedAt = DateTimeOffset.FromUnixTimeMilliseconds(EndedAtUtcMs);
        TimeSpan duration = TimeSpan.FromMilliseconds(DurationMs);
        TimeSpan maxHold = TimeSpan.FromMilliseconds(MaxHoldMs);
        JointAngles maxBend = new JointAngles(MaxMcp, MaxPip, MaxDip);

        return new SessionMetricsSummary(sessionId, startedAt, endedAt, duration, RepCount, maxHold, maxBend);
    }
}
