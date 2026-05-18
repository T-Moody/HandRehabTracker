using System.Text.Json.Serialization;
using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Tracking;

public readonly record struct FingerAnglesPayload
{
    [JsonPropertyName("mcp")]
    public double Mcp { get; init; }

    [JsonPropertyName("pip")]
    public double Pip { get; init; }

    [JsonPropertyName("dip")]
    public double Dip { get; init; }

    public JointAngles ToJointAngles()
    {
        return new JointAngles(Mcp, Pip, Dip);
    }
}

public readonly record struct HandAnglesPayload
{
    [JsonPropertyName("thumb")]
    public FingerAnglesPayload Thumb { get; init; }

    [JsonPropertyName("index")]
    public FingerAnglesPayload Index { get; init; }

    [JsonPropertyName("middle")]
    public FingerAnglesPayload Middle { get; init; }

    [JsonPropertyName("ring")]
    public FingerAnglesPayload Ring { get; init; }

    [JsonPropertyName("pinky")]
    public FingerAnglesPayload Pinky { get; init; }

    [JsonPropertyName("timestampMs")]
    public long TimestampMs { get; init; }

    [JsonPropertyName("hand")]
    public string Hand { get; init; }

    public HandAngles ToHandAngles()
    {
        return new HandAngles(
            Thumb.ToJointAngles(),
            Index.ToJointAngles(),
            Middle.ToJointAngles(),
            Ring.ToJointAngles(),
            Pinky.ToJointAngles());
    }
}

public readonly record struct CalibrationProgressPayload
{
    [JsonPropertyName("progress")]
    public double Progress { get; init; }
}

public readonly record struct CalibrationResultPayload
{
    [JsonPropertyName("thumb")]
    public FingerAnglesPayload Thumb { get; init; }

    [JsonPropertyName("index")]
    public FingerAnglesPayload Index { get; init; }

    [JsonPropertyName("middle")]
    public FingerAnglesPayload Middle { get; init; }

    [JsonPropertyName("ring")]
    public FingerAnglesPayload Ring { get; init; }

    [JsonPropertyName("pinky")]
    public FingerAnglesPayload Pinky { get; init; }

    [JsonPropertyName("hand")]
    public string Hand { get; init; }

    public HandAngles ToHandAngles()
    {
        return new HandAngles(
            Thumb.ToJointAngles(),
            Index.ToJointAngles(),
            Middle.ToJointAngles(),
            Ring.ToJointAngles(),
            Pinky.ToJointAngles());
    }
}

public readonly record struct TrackingErrorPayload
{
    [JsonPropertyName("message")]
    public string Message { get; init; }
}
