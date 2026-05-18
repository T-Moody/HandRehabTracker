using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Guided;

public readonly record struct GuidedExerciseSnapshot(
    int RepCount,
    int RepGoal,
    TimeSpan CurrentHold,
    TimeSpan HoldGoal,
    TimeSpan SessionElapsed,
    TimeSpan MaxHold,
    RepPhase Phase,
    bool IsComplete)
{
    public static GuidedExerciseSnapshot Empty => new(
        0,
        0,
        TimeSpan.Zero,
        TimeSpan.Zero,
        TimeSpan.Zero,
        TimeSpan.Zero,
        RepPhase.WaitingForEntry,
        false);

    public double HoldProgress => HoldGoal <= TimeSpan.Zero
        ? 0
        : Math.Clamp(CurrentHold.TotalMilliseconds / HoldGoal.TotalMilliseconds, 0, 1);

    public double RepProgress => RepGoal <= 0
        ? 0
        : Math.Clamp((double)RepCount / RepGoal, 0, 1);
}
