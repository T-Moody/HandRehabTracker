using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Tracking;

public partial class TrackingViewport
{
    [Parameter]
    public string VideoElementId { get; set; } = string.Empty;

    [Parameter]
    public string CanvasElementId { get; set; } = string.Empty;

    [Parameter]
    public string StatusText { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? Overlay { get; set; }
}
