using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Guided;

public readonly record struct GuidedSessionSummary(
    GuidedExerciseSettings Settings,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset EndedAtUtc,
    TimeSpan Duration,
    int RepCount,
    TimeSpan MaxHold,
    HandAngles TargetAngles,
    double TargetPercent);
