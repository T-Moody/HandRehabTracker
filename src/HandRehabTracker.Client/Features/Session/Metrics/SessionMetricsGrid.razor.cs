using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public partial class SessionMetricsGrid
{
    [Parameter]
    public string McpCurrent { get; set; } = string.Empty;

    [Parameter]
    public string McpTarget { get; set; } = string.Empty;

    [Parameter]
    public string PipCurrent { get; set; } = string.Empty;

    [Parameter]
    public string PipTarget { get; set; } = string.Empty;

    [Parameter]
    public string DipCurrent { get; set; } = string.Empty;

    [Parameter]
    public string DipTarget { get; set; } = string.Empty;
}
