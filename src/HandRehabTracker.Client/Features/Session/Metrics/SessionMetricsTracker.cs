using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public sealed class SessionMetricsTracker
{
    private readonly SessionId _sessionId;
    private readonly DateTimeOffset _startedAtUtc;
    private readonly JointAngles _enterAngles;
    private readonly JointAngles _exitAngles;
    private long? _lastTimestampMs;
    private long _sessionElapsedMs;
    private long _currentHoldMs;
    private long _maxHoldMs;
    private int _repCount;
    private JointAngles _maxAngles;
    private RepState _state;

    public SessionMetricsTracker(SessionId sessionId, JointAngles targetAngles, DateTimeOffset startedAtUtc)
    {
        _sessionId = sessionId;
        _enterAngles = targetAngles.Scale(ValidationConstants.RepEnterThresholdRatio);
        _exitAngles = targetAngles.Scale(ValidationConstants.RepExitThresholdRatio);
        _startedAtUtc = startedAtUtc;
        _maxAngles = JointAngles.Empty;
        _state = RepState.WaitingForEntry;
    }

    public SessionMetricsSnapshot Update(long timestampMs, JointAngles currentAngles)
    {
        long deltaMs = GetDelta(timestampMs);
        _sessionElapsedMs += deltaMs;
        UpdateMaxAngles(currentAngles);
        UpdateRepState(currentAngles, deltaMs);
        return BuildSnapshot();
    }

    public SessionMetricsSummary BuildSummary(DateTimeOffset endedAtUtc)
    {
        TimeSpan duration = _sessionElapsedMs > 0
            ? TimeSpan.FromMilliseconds(_sessionElapsedMs)
            : endedAtUtc - _startedAtUtc;
        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }
        TimeSpan maxHold = TimeSpan.FromMilliseconds(_maxHoldMs);
        return new SessionMetricsSummary(_sessionId, _startedAtUtc, endedAtUtc, duration, _repCount, maxHold, _maxAngles);
    }

    private long GetDelta(long timestampMs)
    {
        if (!_lastTimestampMs.HasValue)
        {
            _lastTimestampMs = timestampMs;
            return 0;
        }

        long deltaMs = timestampMs - _lastTimestampMs.Value;
        _lastTimestampMs = timestampMs;
        return deltaMs < 0 ? 0 : deltaMs;
    }

    private void UpdateMaxAngles(JointAngles currentAngles)
    {
        _maxAngles = new JointAngles(
            Math.Max(_maxAngles.Mcp, currentAngles.Mcp),
            Math.Max(_maxAngles.Pip, currentAngles.Pip),
            Math.Max(_maxAngles.Dip, currentAngles.Dip));
    }

    private void UpdateRepState(JointAngles currentAngles, long deltaMs)
    {
        bool aboveTarget = currentAngles.Mcp >= _enterAngles.Mcp
            && currentAngles.Pip >= _enterAngles.Pip
            && currentAngles.Dip >= _enterAngles.Dip;

        bool belowExit = currentAngles.Mcp <= _exitAngles.Mcp
            && currentAngles.Pip <= _exitAngles.Pip
            && currentAngles.Dip <= _exitAngles.Dip;

        if (_state == RepState.WaitingForEntry)
        {
            _currentHoldMs = 0;

            if (aboveTarget)
            {
                _state = RepState.Holding;
            }

            return;
        }

        if (_state == RepState.Holding)
        {
            if (aboveTarget)
            {
                _currentHoldMs += deltaMs;
                _maxHoldMs = Math.Max(_maxHoldMs, _currentHoldMs);

                if (_currentHoldMs >= ValidationConstants.RepHoldMinimumMs)
                {
                    _state = RepState.ReadyForExit;
                }

                return;
            }

            if (belowExit)
            {
                _currentHoldMs = 0;
                _state = RepState.WaitingForEntry;
            }

            return;
        }

        if (aboveTarget)
        {
            _currentHoldMs += deltaMs;
            _maxHoldMs = Math.Max(_maxHoldMs, _currentHoldMs);
            return;
        }

        if (belowExit)
        {
            _repCount++;
            _currentHoldMs = 0;
            _state = RepState.WaitingForEntry;
        }
    }

    private SessionMetricsSnapshot BuildSnapshot()
    {
        TimeSpan currentHold = TimeSpan.FromMilliseconds(_currentHoldMs);
        TimeSpan sessionElapsed = TimeSpan.FromMilliseconds(_sessionElapsedMs);
        TimeSpan maxHold = TimeSpan.FromMilliseconds(_maxHoldMs);
        return new SessionMetricsSnapshot(_repCount, currentHold, sessionElapsed, _maxAngles, maxHold);
    }

    private enum RepState
    {
        WaitingForEntry,
        Holding,
        ReadyForExit
    }
}
