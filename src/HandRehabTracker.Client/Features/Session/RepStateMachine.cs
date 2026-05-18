namespace HandRehabTracker.Client.Features.Session;

public readonly record struct RepStateInput(bool AboveTarget, bool BelowExit, long DeltaMs);

public readonly record struct RepStateSnapshot(int RepCount, TimeSpan CurrentHold, TimeSpan MaxHold, RepPhase Phase)
{
    public static RepStateSnapshot Empty => new(0, TimeSpan.Zero, TimeSpan.Zero, RepPhase.WaitingForEntry);
}

public enum RepPhase
{
    WaitingForEntry,
    Holding,
    ReadyForExit
}

public sealed class RepStateMachine
{
    private readonly long _holdMinimumMs;
    private long _currentHoldMs;
    private long _maxHoldMs;
    private int _repCount;
    private RepPhase _phase;

    public RepStateMachine(TimeSpan holdMinimum)
    {
        _holdMinimumMs = (long)Math.Max(0, holdMinimum.TotalMilliseconds);
        _phase = RepPhase.WaitingForEntry;
    }

    public int RepCount => _repCount;

    public TimeSpan CurrentHold => TimeSpan.FromMilliseconds(_currentHoldMs);

    public TimeSpan MaxHold => TimeSpan.FromMilliseconds(_maxHoldMs);

    public RepPhase Phase => _phase;

    public RepStateSnapshot Update(RepStateInput input)
    {
        bool aboveTarget = input.AboveTarget;
        bool belowExit = input.BelowExit;
        long deltaMs = input.DeltaMs;
        if (deltaMs < 0)
        {
            deltaMs = 0;
        }

        if (_phase == RepPhase.WaitingForEntry)
        {
            _currentHoldMs = 0;

            if (aboveTarget)
            {
                _phase = RepPhase.Holding;
            }

            return BuildSnapshot();
        }

        if (_phase == RepPhase.Holding)
        {
            if (aboveTarget)
            {
                _currentHoldMs += deltaMs;
                _maxHoldMs = Math.Max(_maxHoldMs, _currentHoldMs);

                if (_currentHoldMs >= _holdMinimumMs)
                {
                    _phase = RepPhase.ReadyForExit;
                }

                return BuildSnapshot();
            }

            if (belowExit)
            {
                _currentHoldMs = 0;
                _phase = RepPhase.WaitingForEntry;
            }

            return BuildSnapshot();
        }

        if (aboveTarget)
        {
            _currentHoldMs += deltaMs;
            _maxHoldMs = Math.Max(_maxHoldMs, _currentHoldMs);
            return BuildSnapshot();
        }

        if (belowExit)
        {
            _repCount++;
            _currentHoldMs = 0;
            _phase = RepPhase.WaitingForEntry;
        }

        return BuildSnapshot();
    }

    private RepStateSnapshot BuildSnapshot()
    {
        return new RepStateSnapshot(
            _repCount,
            TimeSpan.FromMilliseconds(_currentHoldMs),
            TimeSpan.FromMilliseconds(_maxHoldMs),
            _phase);
    }
}
