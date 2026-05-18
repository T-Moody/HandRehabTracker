using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Tracking;

public partial class TrackingViewport
{
    [Parameter]
    public string VideoElementId { get; set; } = string.Empty;

    [Parameter]
    public string CanvasElementId { get; set; } = string.Empty;

    [Parameter]
    public bool IsCalibrating { get; set; }

    [Parameter]
    public bool IsTracking { get; set; }

    [Parameter]
    public bool HasSessionBaseline { get; set; }

    [Parameter]
    public string StatusText { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? Overlay { get; set; }

    [Parameter]
    public EventCallback StartTracking { get; set; }

    [Parameter]
    public EventCallback StopTracking { get; set; }
}
