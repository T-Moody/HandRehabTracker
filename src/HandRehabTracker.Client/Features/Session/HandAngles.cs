namespace HandRehabTracker.Client.Features.Session;

public readonly record struct HandAngles(
    JointAngles Thumb,
    JointAngles Index,
    JointAngles Middle,
    JointAngles Ring,
    JointAngles Pinky)
{
    public static HandAngles Empty => new(
        JointAngles.Empty,
        JointAngles.Empty,
        JointAngles.Empty,
        JointAngles.Empty,
        JointAngles.Empty);

    public HandAngles Scale(double factor)
    {
        return new HandAngles(
            Thumb.Scale(factor),
            Index.Scale(factor),
            Middle.Scale(factor),
            Ring.Scale(factor),
            Pinky.Scale(factor));
    }

    public JointAngles GetFinger(FingerName finger)
    {
        return finger switch
        {
            FingerName.Thumb => Thumb,
            FingerName.Index => Index,
            FingerName.Middle => Middle,
            FingerName.Ring => Ring,
            FingerName.Pinky => Pinky,
            _ => Index
        };
    }

    public bool IsAtLeast(HandAngles other)
    {
        return Thumb.IsAtLeast(other.Thumb)
            && Index.IsAtLeast(other.Index)
            && Middle.IsAtLeast(other.Middle)
            && Ring.IsAtLeast(other.Ring)
            && Pinky.IsAtLeast(other.Pinky);
    }

    public bool IsAtMost(HandAngles other)
    {
        return Thumb.IsAtMost(other.Thumb)
            && Index.IsAtMost(other.Index)
            && Middle.IsAtMost(other.Middle)
            && Ring.IsAtMost(other.Ring)
            && Pinky.IsAtMost(other.Pinky);
    }

    public HandAngles Max(HandAngles other)
    {
        return new HandAngles(
            Thumb.Max(other.Thumb),
            Index.Max(other.Index),
            Middle.Max(other.Middle),
            Ring.Max(other.Ring),
            Pinky.Max(other.Pinky));
    }
}
