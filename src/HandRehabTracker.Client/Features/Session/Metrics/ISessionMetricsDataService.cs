namespace HandRehabTracker.Client.Features.Session.Metrics;

public interface ISessionMetricsDataService
{
    ValueTask SaveAsync(SessionMetricsSummary summary, CancellationToken cancellationToken);
    ValueTask<SessionMetricsSummary?> GetLatestAsync(CancellationToken cancellationToken);
    ValueTask<IReadOnlyList<SessionMetricsSummary>> GetAllAsync(CancellationToken cancellationToken);
}
