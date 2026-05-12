using System.Text.Json;
using HandRehabTracker.Client.Features.Session;
using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Calibration;

public sealed class SessionCalibrationDataService : ISessionCalibrationDataService
{
    private const string StorageKey = "handrehab.session.baseline";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IJSRuntime _jsRuntime;

    public SessionCalibrationDataService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask<GoodHandCalibration?> GetAsync(CancellationToken cancellationToken)
    {
        string? json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", cancellationToken, StorageKey);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            GoodHandCalibration calibration = JsonSerializer.Deserialize<GoodHandCalibration>(json, SerializerOptions);
            if (calibration.TargetPercent <= 0)
            {
                calibration = calibration with { TargetPercent = ValidationConstants.DefaultTargetPercent };
            }
            return calibration;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async ValueTask SaveAsync(GoodHandCalibration baseline, CancellationToken cancellationToken)
    {
        string json = JsonSerializer.Serialize(baseline, SerializerOptions);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", cancellationToken, StorageKey, json);
    }

    public async ValueTask ClearAsync(CancellationToken cancellationToken)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", cancellationToken, StorageKey);
    }
}
