using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public sealed class SessionMetricsTracker
{
    private readonly SessionId _sessionId;
    private readonly DateTimeOffset _startedAtUtc;
    private readonly JointAngles _enterAngles;
    private readonly JointAngles _exitAngles;
    private readonly RepTrackingEngine _repTracking;
    private JointAngles _maxAngles;

    public SessionMetricsTracker(SessionId sessionId, JointAngles targetAngles, DateTimeOffset startedAtUtc)
    {
        _sessionId = sessionId;
        _enterAngles = targetAngles.Scale(ValidationConstants.RepEnterThresholdRatio);
        _exitAngles = targetAngles.Scale(ValidationConstants.RepExitThresholdRatio);
        _startedAtUtc = startedAtUtc;
        _maxAngles = JointAngles.Empty;
        TimeSpan holdMinimum = TimeSpan.FromMilliseconds(ValidationConstants.RepHoldMinimumMs);
        _repTracking = new RepTrackingEngine(holdMinimum);
    }

    public SessionMetricsSnapshot Update(long timestampMs, JointAngles currentAngles)
    {
        UpdateMaxAngles(currentAngles);
        RepStateSnapshot repSnapshot = UpdateRepState(timestampMs, currentAngles);
        return BuildSnapshot(repSnapshot);
    }

    public SessionMetricsSummary BuildSummary(DateTimeOffset endedAtUtc)
    {
        TimeSpan duration = _repTracking.SessionElapsed > TimeSpan.Zero
            ? _repTracking.SessionElapsed
            : endedAtUtc - _startedAtUtc;
        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }
        TimeSpan maxHold = _repTracking.MaxHold;
        return new SessionMetricsSummary(_sessionId, _startedAtUtc, endedAtUtc, duration, _repTracking.RepCount, maxHold, _maxAngles);
    }

    private void UpdateMaxAngles(JointAngles currentAngles)
    {
        _maxAngles = _maxAngles.Max(currentAngles);
    }

    private RepStateSnapshot UpdateRepState(long timestampMs, JointAngles currentAngles)
    {
        bool aboveTarget = currentAngles.IsAtLeast(_enterAngles);
        bool belowExit = currentAngles.IsAtMost(_exitAngles);
        return _repTracking.Update(timestampMs, aboveTarget, belowExit);
    }

    private SessionMetricsSnapshot BuildSnapshot(RepStateSnapshot repSnapshot)
    {
        return new SessionMetricsSnapshot(
            repSnapshot.RepCount,
            repSnapshot.CurrentHold,
            _repTracking.SessionElapsed,
            _maxAngles,
            repSnapshot.MaxHold);
    }
}
