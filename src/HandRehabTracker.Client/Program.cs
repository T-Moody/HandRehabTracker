using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using HandRehabTracker.Client;
using HandRehabTracker.Client.Features.Progress;
using HandRehabTracker.Client.Features.Session.Calibration;
using HandRehabTracker.Client.Features.Session.Guided;
using HandRehabTracker.Client.Features.Session.Metrics;
using HandRehabTracker.Client.Features.Session.Tracking;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<ISessionCalibrationDataService, SessionCalibrationDataService>();
builder.Services.AddScoped<ISessionMetricsDataService, SessionMetricsDataService>();
builder.Services.AddScoped<IGuidedExerciseSettingsDataService, GuidedExerciseSettingsDataService>();
builder.Services.AddScoped<IGuidedSessionSummaryDataService, GuidedSessionSummaryDataService>();
builder.Services.AddScoped<IGuidedSessionHistoryDataService, GuidedSessionHistoryDataService>();
builder.Services.AddScoped<IProgressInsightsDataService, ProgressInsightsDataService>();
builder.Services.AddScoped<HandTrackingInteropService>();

await builder.Build().RunAsync();
