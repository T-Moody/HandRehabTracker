using System.Text.Json;
using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Guided;

public sealed class GuidedSessionSummaryDataService : IGuidedSessionSummaryDataService
{
    private const string StorageKey = "handrehab.session.guided.latest";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _jsRuntime;

    public GuidedSessionSummaryDataService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask<GuidedSessionSummary?> GetLatestAsync(CancellationToken cancellationToken)
    {
        string? json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", cancellationToken, StorageKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<GuidedSessionSummary>(json, SerializerOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async ValueTask SaveAsync(GuidedSessionSummary summary, CancellationToken cancellationToken)
    {
        string json = JsonSerializer.Serialize(summary, SerializerOptions);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", cancellationToken, StorageKey, json);
    }
}
