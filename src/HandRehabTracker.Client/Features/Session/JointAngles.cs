namespace HandRehabTracker.Client.Features.Session;

public readonly record struct JointAngles(double Mcp, double Pip, double Dip)
{
    public static JointAngles Empty => new(0, 0, 0);

    public JointAngles Scale(double factor)
    {
        return new JointAngles(Mcp * factor, Pip * factor, Dip * factor);
    }

    public JointAngles Max(JointAngles other)
    {
        return new JointAngles(
            Math.Max(Mcp, other.Mcp),
            Math.Max(Pip, other.Pip),
            Math.Max(Dip, other.Dip));
    }

    public bool IsAtLeast(JointAngles other)
    {
        return Mcp >= other.Mcp
            && Pip >= other.Pip
            && Dip >= other.Dip;
    }

    public bool IsAtMost(JointAngles other)
    {
        return Mcp <= other.Mcp
            && Pip <= other.Pip
            && Dip <= other.Dip;
    }
}
