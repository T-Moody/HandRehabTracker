namespace HandRehabTracker.Client.Features.Session.Tracking;

public sealed class HandTrackingStartOptions
{
    public string VideoElementId { get; init; } = string.Empty;
    public string CanvasElementId { get; init; } = string.Empty;
    public string GoodHand { get; init; } = string.Empty;
    public string TrackedHand { get; init; } = string.Empty;
    public string FacingMode { get; init; } = "user";
    public int CalibrationDurationMs { get; init; }
    public int MinEmitIntervalMs { get; init; }
    public string TasksVisionPath { get; init; } = string.Empty;
    public string WasmRoot { get; init; } = string.Empty;
    public string ModelPath { get; init; } = string.Empty;
}
