using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Guided;

public sealed class GuidedSessionHistoryDataService : IGuidedSessionHistoryDataService, IAsyncDisposable
{
    private const string ModulePath = "./js/session-metrics-storage.js";

    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public GuidedSessionHistoryDataService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask SaveAsync(GuidedSessionSummary summary, CancellationToken cancellationToken)
    {
        GuidedSessionStorageRecord record = GuidedSessionStorageRecord.FromSummary(summary);
        IJSObjectReference module = await GetModuleAsync();
        await module.InvokeVoidAsync("saveGuidedSession", cancellationToken, record);
    }

    public async ValueTask<GuidedSessionSummary?> GetLatestAsync(CancellationToken cancellationToken)
    {
        IJSObjectReference module = await GetModuleAsync();
        GuidedSessionStorageRecord? record = await module.InvokeAsync<GuidedSessionStorageRecord?>(
            "getLatestGuidedSession",
            cancellationToken);
        if (!record.HasValue)
        {
            return null;
        }

        return record.Value.ToSummary();
    }

    public async ValueTask<IReadOnlyList<GuidedSessionSummary>> GetAllAsync(CancellationToken cancellationToken)
    {
        IJSObjectReference module = await GetModuleAsync();
        GuidedSessionStorageRecord[]? records = await module.InvokeAsync<GuidedSessionStorageRecord[]?>(
            "getAllGuidedSessions",
            cancellationToken);
        if (records is null || records.Length == 0)
        {
            return [];
        }

        GuidedSessionSummary[] summaries = new GuidedSessionSummary[records.Length];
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
