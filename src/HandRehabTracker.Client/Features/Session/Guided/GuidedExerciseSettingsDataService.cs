using System.Text.Json;
using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Guided;

public sealed class GuidedExerciseSettingsDataService : IGuidedExerciseSettingsDataService
{
    private const string StorageKey = "handrehab.session.guided.settings";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _jsRuntime;

    public GuidedExerciseSettingsDataService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask<GuidedExerciseSettings> GetAsync(CancellationToken cancellationToken)
    {
        string? json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", cancellationToken, StorageKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return GuidedExerciseSettings.Default;
        }

        try
        {
            GuidedExerciseSettings settings = JsonSerializer.Deserialize<GuidedExerciseSettings>(json, SerializerOptions);
            return settings.Normalize();
        }
        catch (JsonException)
        {
            return GuidedExerciseSettings.Default;
        }
    }

    public async ValueTask SaveAsync(GuidedExerciseSettings settings, CancellationToken cancellationToken)
    {
        GuidedExerciseSettings normalized = settings.Normalize();
        string json = JsonSerializer.Serialize(normalized, SerializerOptions);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", cancellationToken, StorageKey, json);
    }
}
