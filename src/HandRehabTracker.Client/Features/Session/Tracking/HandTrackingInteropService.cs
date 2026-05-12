using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session.Tracking;

public sealed class HandTrackingInteropService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;

    public HandTrackingInteropService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask InitializeAsync()
    {
        if (_module is not null)
        {
            return;
        }

        _module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/hand-tracker.js");
    }

    public async ValueTask StartCalibrationAsync<T>(DotNetObjectReference<T> dotNetRef, HandTrackingStartOptions options)
        where T : class
    {
        await InitializeAsync();
        await _module!.InvokeVoidAsync("startCalibration", dotNetRef, options);
    }

    public async ValueTask StartTrackingAsync<T>(DotNetObjectReference<T> dotNetRef, HandTrackingStartOptions options)
        where T : class
    {
        await InitializeAsync();
        await _module!.InvokeVoidAsync("startTracking", dotNetRef, options);
    }

    public async ValueTask StopAsync()
    {
        if (_module is null)
        {
            return;
        }

        await _module.InvokeVoidAsync("stop");
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            await _module.DisposeAsync();
        }
    }
}
