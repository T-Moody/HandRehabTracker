using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Guided;

public readonly record struct GuidedExerciseSettings(GuidedHandMode HandMode, FingerName Finger, int HoldSeconds, int RepGoal)
{
    public static GuidedExerciseSettings Default => new(
        GuidedHandMode.SingleFinger,
        ValidationConstants.DefaultGuidedFinger,
        ValidationConstants.DefaultGuidedHoldSeconds,
        ValidationConstants.DefaultGuidedRepGoal);

    public GuidedExerciseSettings Normalize()
    {
        GuidedHandMode handMode = Enum.IsDefined(typeof(GuidedHandMode), HandMode)
            ? HandMode
            : GuidedHandMode.SingleFinger;
        FingerName finger = Enum.IsDefined(typeof(FingerName), Finger)
            ? Finger
            : ValidationConstants.DefaultGuidedFinger;
        int holdSeconds = IsValidOption(ValidationConstants.GuidedHoldSecondsOptions, HoldSeconds)
            ? HoldSeconds
            : ValidationConstants.DefaultGuidedHoldSeconds;
        int repGoal = IsValidOption(ValidationConstants.GuidedRepGoalOptions, RepGoal)
            ? RepGoal
            : ValidationConstants.DefaultGuidedRepGoal;

        return new GuidedExerciseSettings(handMode, finger, holdSeconds, repGoal);
    }

    private static bool IsValidOption(int[] options, int value)
    {
        return Array.IndexOf(options, value) >= 0;
    }
}
