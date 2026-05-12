using System.Text.Json.Serialization;

namespace HandRehabTracker.Client.Features.Session.Tracking;

public readonly record struct HandAnglesPayload
{
    [JsonPropertyName("mcp")]
    public double Mcp { get; init; }

    [JsonPropertyName("pip")]
    public double Pip { get; init; }

    [JsonPropertyName("dip")]
    public double Dip { get; init; }

    [JsonPropertyName("timestampMs")]
    public long TimestampMs { get; init; }

    [JsonPropertyName("hand")]
    public string Hand { get; init; }
}

public readonly record struct CalibrationProgressPayload
{
    [JsonPropertyName("progress")]
    public double Progress { get; init; }
}

public readonly record struct CalibrationResultPayload
{
    [JsonPropertyName("mcp")]
    public double Mcp { get; init; }

    [JsonPropertyName("pip")]
    public double Pip { get; init; }

    [JsonPropertyName("dip")]
    public double Dip { get; init; }

    [JsonPropertyName("hand")]
    public string Hand { get; init; }
}

public readonly record struct TrackingErrorPayload
{
    [JsonPropertyName("message")]
    public string Message { get; init; }
}
