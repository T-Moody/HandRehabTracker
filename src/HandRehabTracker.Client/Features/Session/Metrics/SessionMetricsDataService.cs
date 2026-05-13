using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Metrics;

public sealed class SessionMetricsDataService : ISessionMetricsDataService, IAsyncDisposable
{
    private const string ModulePath = "./js/session-metrics-storage.js";

    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public SessionMetricsDataService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask SaveAsync(SessionMetricsSummary summary, CancellationToken cancellationToken)
    {
        SessionMetricsStorageRecord record = SessionMetricsStorageRecord.FromSummary(summary);
        IJSObjectReference module = await GetModuleAsync();
        await module.InvokeVoidAsync("saveSession", cancellationToken, record);
    }

    public async ValueTask<SessionMetricsSummary?> GetLatestAsync(CancellationToken cancellationToken)
    {
        IJSObjectReference module = await GetModuleAsync();
        SessionMetricsStorageRecord? record = await module.InvokeAsync<SessionMetricsStorageRecord?>(
            "getLatestSession",
            cancellationToken);
        if (!record.HasValue)
        {
            return null;
        }

        return record.Value.ToSummary();
    }

    public async ValueTask<IReadOnlyList<SessionMetricsSummary>> GetAllAsync(CancellationToken cancellationToken)
    {
        IJSObjectReference module = await GetModuleAsync();
        SessionMetricsStorageRecord[]? records = await module.InvokeAsync<SessionMetricsStorageRecord[]?>(
            "getAllSessions",
            cancellationToken);
        if (records is null || records.Length == 0)
        {
            return [];
        }

        SessionMetricsSummary[] summaries = new SessionMetricsSummary[records.Length];
        for (int index = 0; index < records.Length; index++)
        {
            summaries[index] = records[index].ToSummary();
        }

        return summaries;
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            await _module.DisposeAsync();
        }
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync()
    {
        if (_module is not null)
        {
            return _module;
        }

        _module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);
        return _module;
    }
}
