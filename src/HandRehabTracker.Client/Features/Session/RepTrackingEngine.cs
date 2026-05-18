namespace HandRehabTracker.Client.Features.Session;

public sealed class RepTrackingEngine
{
    private readonly RepStateMachine _repStateMachine;
    private long? _lastTimestampMs;
    private long _sessionElapsedMs;

    public RepTrackingEngine(TimeSpan holdMinimum)
    {
        _repStateMachine = new RepStateMachine(holdMinimum);
    }

    public TimeSpan SessionElapsed => TimeSpan.FromMilliseconds(_sessionElapsedMs);

    public int RepCount => _repStateMachine.RepCount;

    public TimeSpan MaxHold => _repStateMachine.MaxHold;

    public RepStateSnapshot Update(long timestampMs, bool aboveTarget, bool belowExit)
    {
        long deltaMs = GetDelta(timestampMs);
        _sessionElapsedMs += deltaMs;

        RepStateInput input = new RepStateInput(aboveTarget, belowExit, deltaMs);
        return _repStateMachine.Update(input);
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
}
