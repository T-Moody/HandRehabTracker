namespace HandRehabTracker.Client.Features.Progress;

public interface IProgressInsightsDataService
{
    ValueTask<ProgressSnapshot> GetSnapshotAsync(CancellationToken cancellationToken);
}
