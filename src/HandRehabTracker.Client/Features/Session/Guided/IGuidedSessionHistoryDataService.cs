namespace HandRehabTracker.Client.Features.Session.Guided;

public interface IGuidedSessionHistoryDataService
{
    ValueTask SaveAsync(GuidedSessionSummary summary, CancellationToken cancellationToken);
    ValueTask<GuidedSessionSummary?> GetLatestAsync(CancellationToken cancellationToken);
    ValueTask<IReadOnlyList<GuidedSessionSummary>> GetAllAsync(CancellationToken cancellationToken);
}
