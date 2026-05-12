using HandRehabTracker.Client.Features.Session;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Calibration;

public partial class CalibrationPanel
{
    [Parameter]
    public HandSide GoodHand { get; set; }

    [Parameter]
    public EventCallback<HandSide> GoodHandChanged { get; set; }

    [Parameter]
    public bool IsCalibrating { get; set; }

    [Parameter]
    public bool IsTracking { get; set; }

    [Parameter]
    public double CalibrationProgress { get; set; }

    [Parameter]
    public bool HasSessionBaseline { get; set; }

    [Parameter]
    public string LastCalibration { get; set; } = string.Empty;

    [Parameter]
    public double TargetPercent { get; set; }

    [Parameter]
    public IReadOnlyList<double> TargetPercentOptions { get; set; } = Array.Empty<double>();

    [Parameter]
    public EventCallback<double> TargetPercentChanged { get; set; }

    [Parameter]
    public int CalibrationSecondsRemaining { get; set; }

    [Parameter]
    public EventCallback StartCalibration { get; set; }

    [Parameter]
    public EventCallback StartTracking { get; set; }

    public double CalibrationProgressPercent => Math.Clamp(CalibrationProgress * 100, 0, 100);

    public string LastCalibrationText => string.IsNullOrWhiteSpace(LastCalibration)
        ? "No baseline stored yet."
        : $"Last baseline: {LastCalibration}";

    public string TargetPercentText => $"{TargetPercent:P0}";

    public string CalibrationActionText => HasSessionBaseline ? "Recalibrate" : "Start Calibration";

    public string CalibrationCountdownText => IsCalibrating
        ? $"Time remaining: {CalibrationSecondsRemaining}s"
        : string.Empty;

    private Task OnGoodHandChanged(HandSide value)
    {
        return GoodHandChanged.InvokeAsync(value);
    }

    private Task OnTargetPercentChanged(double value)
    {
        return TargetPercentChanged.InvokeAsync(value);
    }

    private static string FormatTargetPercent(double value)
    {
        return $"{value:P0}";
    }
}
