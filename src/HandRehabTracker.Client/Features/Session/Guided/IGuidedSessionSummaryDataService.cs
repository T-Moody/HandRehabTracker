namespace HandRehabTracker.Client.Features.Session.Guided;

public interface IGuidedSessionSummaryDataService
{
    ValueTask<GuidedSessionSummary?> GetLatestAsync(CancellationToken cancellationToken);
    ValueTask SaveAsync(GuidedSessionSummary summary, CancellationToken cancellationToken);
}
