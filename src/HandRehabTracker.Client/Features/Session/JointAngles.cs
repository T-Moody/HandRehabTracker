namespace HandRehabTracker.Client.Features.Session;

public readonly record struct JointAngles(double Mcp, double Pip, double Dip)
{
    public static JointAngles Empty => new(0, 0, 0);

    public JointAngles Scale(double factor)
    {
        return new JointAngles(Mcp * factor, Pip * factor, Dip * factor);
    }
}
