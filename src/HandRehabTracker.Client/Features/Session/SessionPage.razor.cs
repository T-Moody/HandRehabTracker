using System.Globalization;
using HandRehabTracker.Client.Features.Session.Calibration;
using HandRehabTracker.Client.Features.Session.Metrics;
using HandRehabTracker.Client.Features.Session.Tracking;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HandRehabTracker.Client.Features.Session;

public partial class SessionPage : IAsyncDisposable
{
    private const string VideoElementIdValue = "hrt-video";
    private const string CanvasElementIdValue = "hrt-canvas";

    private readonly JointAngles _zeroAngles = JointAngles.Empty;

    private DotNetObjectReference<SessionPage>? _dotNetRef;
    private GoodHandCalibration? _baseline;
    private JointAngles _targetAngles = JointAngles.Empty;
    private JointAngles _currentAngles = JointAngles.Empty;
    private SessionMetricsTracker? _metricsTracker;
    private SessionMetricsSnapshot _metricsSnapshot = SessionMetricsSnapshot.Empty;
    private SessionMetricsSummary? _latestSummary;
    private bool _hasMetricsSnapshot;

    [Inject]
    public HandTrackingInteropService TrackingInterop { get; set; } = null!;

    [Inject]
    public ISessionCalibrationDataService CalibrationDataService { get; set; } = null!;

    [Inject]
    public ISessionMetricsDataService MetricsDataService { get; set; } = null!;

    public HandSide GoodHand { get; private set; } = HandSide.Right;

    public double TargetPercent { get; private set; } = ValidationConstants.DefaultTargetPercent;

    public IReadOnlyList<double> TargetPercentOptions => ValidationConstants.TargetPercentOptions;

    public bool IsCalibrating { get; private set; }

    public bool IsTracking { get; private set; }

    public double CalibrationProgress { get; private set; }

    public int CalibrationSecondsRemaining
    {
        get
        {
            if (!IsCalibrating)
            {
                return 0;
            }

            double clampedProgress = Math.Clamp(CalibrationProgress, 0, 1);
            double secondsRemaining = (1 - clampedProgress) * ValidationConstants.CalibrationDurationMs / 1000d;
            return Math.Max(1, (int)Math.Ceiling(secondsRemaining));
        }
    }

    public bool HasSessionBaseline => _baseline.HasValue;

    public string LastCalibration => _baseline.HasValue
        ? _baseline.Value.CalibratedAt.ToLocalTime().ToString("g")
        : string.Empty;

    public string VideoElementId => VideoElementIdValue;

    public string CanvasElementId => CanvasElementIdValue;

    public string TrackingStatusText => IsTracking ? "Tracking" : "Idle";

    public string McpCurrentText => FormatAngle(_currentAngles.Mcp);

    public string PipCurrentText => FormatAngle(_currentAngles.Pip);

    public string DipCurrentText => FormatAngle(_currentAngles.Dip);

    public string McpTargetText => FormatTarget(_targetAngles.Mcp);

    public string PipTargetText => FormatTarget(_targetAngles.Pip);

    public string DipTargetText => FormatTarget(_targetAngles.Dip);

    public string RepCountText => _hasMetricsSnapshot
        ? _metricsSnapshot.RepCount.ToString(CultureInfo.InvariantCulture)
        : "0";

    public string HoldTimerText => _hasMetricsSnapshot
        ? FormatHoldDuration(_metricsSnapshot.CurrentHold)
        : "--";

    public string MaxBendValueText => _hasMetricsSnapshot
        ? FormatAngle(GetOverallMax(_metricsSnapshot.MaxBend))
        : "--";

    public string MaxBendNoteText => _hasMetricsSnapshot
        ? FormatMaxBendNote(_metricsSnapshot.MaxBend)
        : "MCP -- / PIP -- / DIP --";

    public string SessionTimerText => _hasMetricsSnapshot
        ? FormatSessionDuration(_metricsSnapshot.SessionElapsed)
        : "--";

    public string RepNoteText => "Completed";

    public string HoldNoteText => FormatHoldMinimumNote();

    public string SessionNoteText => "Elapsed";

    public string LatestSessionHeadline => _latestSummary.HasValue
        ? BuildLatestSessionHeadline(_latestSummary.Value)
        : string.Empty;

    public string LatestSessionDetail => _latestSummary.HasValue
        ? BuildLatestSessionDetail(_latestSummary.Value)
        : string.Empty;

    public string ErrorMessage { get; private set; } = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        await LoadBaselineAsync();
        await LoadLatestSummaryAsync();
    }

    private async Task LoadBaselineAsync()
    {
        _baseline = await CalibrationDataService.GetAsync(CancellationToken.None);
        if (_baseline.HasValue)
        {
            GoodHand = _baseline.Value.GoodHand;
            TargetPercent = _baseline.Value.TargetPercent;
            _targetAngles = _baseline.Value.MaxFlexion.Scale(TargetPercent);
        }
    }

    private async Task LoadLatestSummaryAsync()
    {
        _latestSummary = await MetricsDataService.GetLatestAsync(CancellationToken.None);
    }

    public Task OnGoodHandChanged(HandSide side)
    {
        GoodHand = side;
        return Task.CompletedTask;
    }

    public async Task OnTargetPercentChanged(double percent)
    {
        TargetPercent = percent;

        if (_baseline.HasValue)
        {
            _baseline = _baseline.Value with { TargetPercent = TargetPercent };
            _targetAngles = _baseline.Value.MaxFlexion.Scale(TargetPercent);
            await CalibrationDataService.SaveAsync(_baseline.Value, CancellationToken.None);
        }

        await InvokeAsync(StateHasChanged);
    }

    public async Task StartCalibrationAsync()
    {
        if (IsCalibrating)
        {
            return;
        }

        if (IsTracking)
        {
            await StopTrackingAsync();
        }

        ErrorMessage = string.Empty;
        IsCalibrating = true;
        CalibrationProgress = 0;
        StateHasChanged();

        await TrackingInterop.StartCalibrationAsync(_dotNetRef!, BuildOptions(GetGoodHandString()));
    }

    public async Task StartTrackingAsync()
    {
        if (IsTracking)
        {
            return;
        }

        if (!_baseline.HasValue)
        {
            ErrorMessage = "Calibration required before tracking.";
            return;
        }

        ErrorMessage = string.Empty;
        IsTracking = true;
        _currentAngles = _zeroAngles;
        SessionId sessionId = SessionId.New();
        DateTimeOffset startedAtUtc = DateTimeOffset.UtcNow;
        _metricsTracker = new SessionMetricsTracker(sessionId, _targetAngles, startedAtUtc);
        _metricsSnapshot = SessionMetricsSnapshot.Empty;
        _hasMetricsSnapshot = true;
        StateHasChanged();

        await TrackingInterop.StartTrackingAsync(_dotNetRef!, BuildOptions(GetBadHandString()));
    }

    public async Task StopTrackingAsync()
    {
        if (!IsTracking)
        {
            return;
        }

        await TrackingInterop.StopAsync();
        await FinalizeTrackingAsync(true);
    }

    [JSInvokable]
    public async Task OnCalibrationProgress(Tracking.CalibrationProgressPayload payload)
    {
        CalibrationProgress = payload.Progress;
        await InvokeAsync(StateHasChanged);
    }

    [JSInvokable]
    public async Task OnCalibrationComplete(Tracking.CalibrationResultPayload payload)
    {
        JointAngles maxFlexion = new(payload.Mcp, payload.Pip, payload.Dip);
        _baseline = new GoodHandCalibration(GoodHand, maxFlexion, TargetPercent, DateTimeOffset.UtcNow);
        _targetAngles = maxFlexion.Scale(TargetPercent);

        await CalibrationDataService.SaveAsync(_baseline.Value, CancellationToken.None);

        IsCalibrating = false;
        CalibrationProgress = 1;
        await InvokeAsync(StateHasChanged);
    }

    [JSInvokable]
    public async Task OnTrackingUpdate(Tracking.HandAnglesPayload payload)
    {
        _currentAngles = new JointAngles(payload.Mcp, payload.Pip, payload.Dip);
        if (_metricsTracker is not null)
        {
            _metricsSnapshot = _metricsTracker.Update(payload.TimestampMs, _currentAngles);
            _hasMetricsSnapshot = true;
        }
        await InvokeAsync(StateHasChanged);
    }

    [JSInvokable]
    public async Task OnTrackingError(Tracking.TrackingErrorPayload payload)
    {
        string message = payload.Message;
        if (message.Contains("permission", StringComparison.OrdinalIgnoreCase)
            || message.Contains("notallowed", StringComparison.OrdinalIgnoreCase))
        {
            message = "Camera permission denied. Allow camera access for http://localhost:5041 and try again.";
        }

        ErrorMessage = message;
        IsCalibrating = false;
        if (IsTracking)
        {
            await TrackingInterop.StopAsync();
            await FinalizeTrackingAsync(false);
            return;
        }

        IsTracking = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task PersistSessionSummaryAsync()
    {
        if (_metricsTracker is null)
        {
            return;
        }

        SessionMetricsSummary summary = _metricsTracker.BuildSummary(DateTimeOffset.UtcNow);
        await MetricsDataService.SaveAsync(summary, CancellationToken.None);
        _latestSummary = summary;
    }

    private async Task FinalizeTrackingAsync(bool persistSummary)
    {
        if (persistSummary)
        {
            await PersistSessionSummaryAsync();
        }

        IsTracking = false;
        _metricsTracker = null;
        await InvokeAsync(StateHasChanged);
    }

    private HandTrackingStartOptions BuildOptions(string trackedHand)
    {
        return new HandTrackingStartOptions
        {
            VideoElementId = VideoElementIdValue,
            CanvasElementId = CanvasElementIdValue,
            GoodHand = GetGoodHandString(),
            TrackedHand = trackedHand,
            FacingMode = "user",
            CalibrationDurationMs = ValidationConstants.CalibrationDurationMs,
            MinEmitIntervalMs = ValidationConstants.TrackingEmitIntervalMs,
            TasksVisionPath = "/lib/mediapipe/vision_bundle.mjs",
            WasmRoot = "/lib/mediapipe/wasm",
            ModelPath = "/lib/mediapipe/hand_landmarker.task"
        };
    }

    private string GetGoodHandString()
    {
        return GoodHand == HandSide.Left ? "Left" : "Right";
    }

    private string GetBadHandString()
    {
        return GoodHand == HandSide.Left ? "Right" : "Left";
    }

    private static string FormatAngle(double value)
    {
        return value <= 0 ? "--" : $"{Math.Round(value)} deg";
    }

    private static string FormatTarget(double value)
    {
        return value <= 0 ? "Target --" : $"Target {Math.Round(value)} deg";
    }

    private static string FormatHoldDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            return "0.0s";
        }

        if (duration.TotalSeconds < 60)
        {
            double seconds = Math.Round(duration.TotalSeconds, 1, MidpointRounding.AwayFromZero);
            string secondsText = seconds.ToString("0.0", CultureInfo.InvariantCulture);
            return $"{secondsText}s";
        }

        return FormatSessionDuration(duration);
    }

    private static string FormatSessionDuration(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            return "0:00";
        }

        int totalSeconds = (int)Math.Round(duration.TotalSeconds, MidpointRounding.AwayFromZero);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return string.Format(CultureInfo.InvariantCulture, "{0}:{1:D2}", minutes, seconds);
    }

    private static string FormatHoldMinimumNote()
    {
        double seconds = ValidationConstants.RepHoldMinimumMs / 1000d;
        string secondsText = seconds.ToString("0.0", CultureInfo.InvariantCulture);
        return $"Min {secondsText}s";
    }

    private static string FormatMaxBendNote(JointAngles angles)
    {
        return $"MCP {FormatAngle(angles.Mcp)} / PIP {FormatAngle(angles.Pip)} / DIP {FormatAngle(angles.Dip)}";
    }

    private static double GetOverallMax(JointAngles angles)
    {
        double max = Math.Max(angles.Mcp, angles.Pip);
        return Math.Max(max, angles.Dip);
    }

    private static string BuildLatestSessionHeadline(SessionMetricsSummary summary)
    {
        string repText = summary.RepCount.ToString(CultureInfo.InvariantCulture);
        string durationText = FormatSessionDuration(summary.Duration);
        string maxText = FormatAngle(GetOverallMax(summary.MaxBend));
        return $"{repText} reps | {durationText} | max {maxText}";
    }

    private static string BuildLatestSessionDetail(SessionMetricsSummary summary)
    {
        string timestamp = summary.EndedAtUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);
        string maxNote = FormatMaxBendNote(summary.MaxBend);
        return $"{timestamp} | {maxNote}";
    }

    public async ValueTask DisposeAsync()
    {
        if (IsTracking || IsCalibrating)
        {
            await TrackingInterop.StopAsync();
        }

        _dotNetRef?.Dispose();
        await TrackingInterop.DisposeAsync();
    }
}
