using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Guided;

public readonly record struct GuidedSessionStorageRecord(
    string Id,
    long StartedAtUtcMs,
    long EndedAtUtcMs,
    long DurationMs,
    int RepCount,
    long MaxHoldMs,
    double TargetPercent,
    int HandMode,
    int Finger,
    int HoldSeconds,
    int RepGoal,
    double TargetThumbMcp,
    double TargetThumbPip,
    double TargetThumbDip,
    double TargetIndexMcp,
    double TargetIndexPip,
    double TargetIndexDip,
    double TargetMiddleMcp,
    double TargetMiddlePip,
    double TargetMiddleDip,
    double TargetRingMcp,
    double TargetRingPip,
    double TargetRingDip,
    double TargetPinkyMcp,
    double TargetPinkyPip,
    double TargetPinkyDip,
    double MaxThumbMcp,
    double MaxThumbPip,
    double MaxThumbDip,
    double MaxIndexMcp,
    double MaxIndexPip,
    double MaxIndexDip,
    double MaxMiddleMcp,
    double MaxMiddlePip,
    double MaxMiddleDip,
    double MaxRingMcp,
    double MaxRingPip,
    double MaxRingDip,
    double MaxPinkyMcp,
    double MaxPinkyPip,
    double MaxPinkyDip)
{
    public static GuidedSessionStorageRecord FromSummary(GuidedSessionSummary summary)
    {
        GuidedExerciseSettings settings = summary.Settings;
        HandAngles targetAngles = summary.TargetAngles;
        HandAngles maxBend = summary.MaxBend;

        return new GuidedSessionStorageRecord(
            summary.Id.ToStorageString(),
            summary.StartedAtUtc.ToUnixTimeMilliseconds(),
            summary.EndedAtUtc.ToUnixTimeMilliseconds(),
            (long)summary.Duration.TotalMilliseconds,
            summary.RepCount,
            (long)summary.MaxHold.TotalMilliseconds,
            summary.TargetPercent,
            (int)settings.HandMode,
            (int)settings.Finger,
            settings.HoldSeconds,
            settings.RepGoal,
            targetAngles.Thumb.Mcp,
            targetAngles.Thumb.Pip,
            targetAngles.Thumb.Dip,
            targetAngles.Index.Mcp,
            targetAngles.Index.Pip,
            targetAngles.Index.Dip,
            targetAngles.Middle.Mcp,
            targetAngles.Middle.Pip,
            targetAngles.Middle.Dip,
            targetAngles.Ring.Mcp,
            targetAngles.Ring.Pip,
            targetAngles.Ring.Dip,
            targetAngles.Pinky.Mcp,
            targetAngles.Pinky.Pip,
            targetAngles.Pinky.Dip,
            maxBend.Thumb.Mcp,
            maxBend.Thumb.Pip,
            maxBend.Thumb.Dip,
            maxBend.Index.Mcp,
            maxBend.Index.Pip,
            maxBend.Index.Dip,
            maxBend.Middle.Mcp,
            maxBend.Middle.Pip,
            maxBend.Middle.Dip,
            maxBend.Ring.Mcp,
            maxBend.Ring.Pip,
            maxBend.Ring.Dip,
            maxBend.Pinky.Mcp,
            maxBend.Pinky.Pip,
            maxBend.Pinky.Dip);
    }

    public GuidedSessionSummary ToSummary()
    {
        SessionId sessionId = SessionId.FromStorageString(Id);
        DateTimeOffset startedAt = DateTimeOffset.FromUnixTimeMilliseconds(StartedAtUtcMs);
        DateTimeOffset endedAt = DateTimeOffset.FromUnixTimeMilliseconds(EndedAtUtcMs);
        TimeSpan duration = TimeSpan.FromMilliseconds(DurationMs);
        TimeSpan maxHold = TimeSpan.FromMilliseconds(MaxHoldMs);
        GuidedExerciseSettings settings = new GuidedExerciseSettings(
            (GuidedHandMode)HandMode,
            (FingerName)Finger,
            HoldSeconds,
            RepGoal).Normalize();
        HandAngles targetAngles = BuildHandAngles(
            TargetThumbMcp,
            TargetThumbPip,
            TargetThumbDip,
            TargetIndexMcp,
            TargetIndexPip,
            TargetIndexDip,
            TargetMiddleMcp,
            TargetMiddlePip,
            TargetMiddleDip,
            TargetRingMcp,
            TargetRingPip,
            TargetRingDip,
            TargetPinkyMcp,
            TargetPinkyPip,
            TargetPinkyDip);
        HandAngles maxBend = BuildHandAngles(
            MaxThumbMcp,
            MaxThumbPip,
            MaxThumbDip,
            MaxIndexMcp,
            MaxIndexPip,
            MaxIndexDip,
            MaxMiddleMcp,
            MaxMiddlePip,
            MaxMiddleDip,
            MaxRingMcp,
            MaxRingPip,
            MaxRingDip,
            MaxPinkyMcp,
            MaxPinkyPip,
            MaxPinkyDip);

        return new GuidedSessionSummary(
            sessionId,
            settings,
            startedAt,
            endedAt,
            duration,
            RepCount,
            maxHold,
            targetAngles,
            TargetPercent,
            maxBend);
    }

    private static HandAngles BuildHandAngles(
        double thumbMcp,
        double thumbPip,
        double thumbDip,
        double indexMcp,
        double indexPip,
        double indexDip,
        double middleMcp,
        double middlePip,
        double middleDip,
        double ringMcp,
        double ringPip,
        double ringDip,
        double pinkyMcp,
        double pinkyPip,
        double pinkyDip)
    {
        JointAngles thumb = new JointAngles(thumbMcp, thumbPip, thumbDip);
        JointAngles index = new JointAngles(indexMcp, indexPip, indexDip);
        JointAngles middle = new JointAngles(middleMcp, middlePip, middleDip);
        JointAngles ring = new JointAngles(ringMcp, ringPip, ringDip);
        JointAngles pinky = new JointAngles(pinkyMcp, pinkyPip, pinkyDip);

        return new HandAngles(thumb, index, middle, ring, pinky);
    }
}
