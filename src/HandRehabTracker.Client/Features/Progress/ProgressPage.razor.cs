using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Progress;

public partial class ProgressPage
{
    private ProgressSnapshot _snapshot = ProgressSnapshot.Empty;

    [Inject]
    public IProgressInsightsDataService ProgressInsightsDataService { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        _snapshot = await ProgressInsightsDataService.GetSnapshotAsync(CancellationToken.None);
    }
}
