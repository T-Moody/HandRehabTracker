using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public partial class SessionMetricCard
{
    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public string Value { get; set; } = string.Empty;

    [Parameter]
    public string Note { get; set; } = string.Empty;
}
