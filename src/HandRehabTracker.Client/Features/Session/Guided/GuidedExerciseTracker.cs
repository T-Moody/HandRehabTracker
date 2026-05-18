using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Guided;

public sealed class GuidedExerciseTracker
{
    private readonly GuidedExerciseSettings _settings;
    private readonly DateTimeOffset _startedAtUtc;
    private readonly HandAngles _targetAngles;
    private readonly HandAngles _enterAngles;
    private readonly HandAngles _exitAngles;
    private readonly RepTrackingEngine _repTracking;

    public GuidedExerciseTracker(GuidedExerciseSettings settings, HandAngles targetAngles, DateTimeOffset startedAtUtc)
    {
        _settings = settings.Normalize();
        _targetAngles = targetAngles;
        _enterAngles = targetAngles.Scale(ValidationConstants.RepEnterThresholdRatio);
        _exitAngles = targetAngles.Scale(ValidationConstants.RepExitThresholdRatio);
        _repTracking = new RepTrackingEngine(TimeSpan.FromSeconds(_settings.HoldSeconds));
        _startedAtUtc = startedAtUtc;
    }

    public HandAngles TargetAngles => _targetAngles;

    public GuidedExerciseSnapshot Update(long timestampMs, HandAngles currentAngles)
    {
        bool aboveTarget = IsAboveTarget(currentAngles);
        bool belowExit = IsBelowExit(currentAngles);
        RepStateSnapshot repSnapshot = _repTracking.Update(timestampMs, aboveTarget, belowExit);
        return BuildSnapshot(repSnapshot);
    }

    public GuidedSessionSummary BuildSummary(DateTimeOffset endedAtUtc, double targetPercent)
    {
        TimeSpan duration = _repTracking.SessionElapsed > TimeSpan.Zero
            ? _repTracking.SessionElapsed
            : endedAtUtc - _startedAtUtc;
        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        return new GuidedSessionSummary(
            _settings,
            _startedAtUtc,
            endedAtUtc,
            duration,
            _repTracking.RepCount,
            _repTracking.MaxHold,
            _targetAngles,
            targetPercent);
    }

    private bool IsAboveTarget(HandAngles current)
    {
        if (_settings.HandMode == GuidedHandMode.WholeHand)
        {
            return current.IsAtLeast(_enterAngles);
        }

        JointAngles targetFinger = _enterAngles.GetFinger(_settings.Finger);
        JointAngles currentFinger = current.GetFinger(_settings.Finger);
        return currentFinger.IsAtLeast(targetFinger);
    }

    private bool IsBelowExit(HandAngles current)
    {
        if (_settings.HandMode == GuidedHandMode.WholeHand)
        {
            return current.IsAtMost(_exitAngles);
        }

        JointAngles exitFinger = _exitAngles.GetFinger(_settings.Finger);
        JointAngles currentFinger = current.GetFinger(_settings.Finger);
        return currentFinger.IsAtMost(exitFinger);
    }

    private GuidedExerciseSnapshot BuildSnapshot(RepStateSnapshot repSnapshot)
    {
        TimeSpan holdGoal = TimeSpan.FromSeconds(_settings.HoldSeconds);
        TimeSpan sessionElapsed = _repTracking.SessionElapsed;
        bool isComplete = repSnapshot.RepCount >= _settings.RepGoal;

        return new GuidedExerciseSnapshot(
            repSnapshot.RepCount,
            _settings.RepGoal,
            repSnapshot.CurrentHold,
            holdGoal,
            sessionElapsed,
            repSnapshot.MaxHold,
            repSnapshot.Phase,
            isComplete);
    }
}
