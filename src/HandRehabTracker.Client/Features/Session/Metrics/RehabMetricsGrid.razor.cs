using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public partial class RehabMetricsGrid
{
    [Parameter]
    public string RepCount { get; set; } = string.Empty;

    [Parameter]
    public string RepNote { get; set; } = string.Empty;

    [Parameter]
    public string HoldTimer { get; set; } = string.Empty;

    [Parameter]
    public string HoldNote { get; set; } = string.Empty;

    [Parameter]
    public string MaxBend { get; set; } = string.Empty;

    [Parameter]
    public string MaxBendNote { get; set; } = string.Empty;

    [Parameter]
    public string SessionTimer { get; set; } = string.Empty;

    [Parameter]
    public string SessionNote { get; set; } = string.Empty;
}
