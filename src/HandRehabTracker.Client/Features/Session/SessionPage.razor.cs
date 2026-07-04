using System.Globalization;
using HandRehabTracker.Client.Features.Session.Calibration;
using HandRehabTracker.Client.Features.Session.Guided;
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
    private readonly HandAngles _zeroHandAngles = HandAngles.Empty;

    private DotNetObjectReference<SessionPage>? _dotNetRef;
    private GoodHandCalibration? _baseline;
    private HandAngles _targetHandAngles = HandAngles.Empty;
    private HandAngles _currentHandAngles = HandAngles.Empty;
    private JointAngles _targetAngles = JointAngles.Empty;
    private JointAngles _currentAngles = JointAngles.Empty;
    private SessionMetricsTracker? _metricsTracker;
    private SessionMetricsSnapshot _metricsSnapshot = SessionMetricsSnapshot.Empty;
    private SessionMetricsSummary? _latestSummary;
    private bool _hasMetricsSnapshot;
    private GuidedExerciseSettings _guidedSettings = GuidedExerciseSettings.Default;
    private GuidedExerciseTracker? _guidedTracker;
    private GuidedExerciseSnapshot _guidedSnapshot = GuidedExerciseSnapshot.Empty;
    private GuidedSessionSummary? _guidedSummary;
    private bool _hasGuidedSnapshot;
    private bool _isCompletingGuided;
    private SessionTrackingMode _trackingMode = SessionTrackingMode.Idle;
    private bool _showAdvanced;
    private bool _showGuidedSettings;

    [Inject]
    public HandTrackingInteropService TrackingInterop { get; set; } = null!;

    [Inject]
    public ISessionCalibrationDataService CalibrationDataService { get; set; } = null!;

    [Inject]
    public ISessionMetricsDataService MetricsDataService { get; set; } = null!;

    [Inject]
    public IGuidedExerciseSettingsDataService GuidedSettingsDataService { get; set; } = null!;

    [Inject]
    public IGuidedSessionSummaryDataService GuidedSummaryDataService { get; set; } = null!;

    [Inject]
    public IGuidedSessionHistoryDataService GuidedHistoryDataService { get; set; } = null!;

    public HandSide GoodHand { get; private set; } = HandSide.Right;

    public double TargetPercent { get; private set; } = ValidationConstants.DefaultTargetPercent;

    public IReadOnlyList<double> TargetPercentOptions => ValidationConstants.TargetPercentOptions;

    public IReadOnlyList<int> GuidedHoldSecondsOptions => ValidationConstants.GuidedHoldSecondsOptions;

    public IReadOnlyList<int> GuidedRepGoalOptions => ValidationConstants.GuidedRepGoalOptions;

    public bool IsCalibrating { get; private set; }

    public bool IsTracking => _trackingMode != SessionTrackingMode.Idle;

    public bool IsGuidedTracking => _trackingMode == SessionTrackingMode.Guided;

    public bool IsFreeTracking => _trackingMode == SessionTrackingMode.Free;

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

    public string TrackingStatusText => IsCalibrating
        ? "Calibrating"
        : _trackingMode switch
        {
            SessionTrackingMode.Guided => "Guided",
            SessionTrackingMode.Free => "Tracking",
            _ => "Idle"
        };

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

    public string GuidedTargetHeadline => _baseline.HasValue
        ? $"Target {TargetPercent:P0} of baseline"
        : "Target --";

    public string GuidedTargetDetail => _baseline.HasValue
        ? BuildGuidedTargetDetail()
        : "Calibrate to view target angles.";

    public string GuidedOverlayTargetText => _baseline.HasValue
        ? $"Target {TargetPercent:P0} baseline"
        : "Target --";

    public string GuidedOverlayTargetDetail => _baseline.HasValue
        ? BuildGuidedOverlayTargetDetail()
        : string.Empty;

    public GuidedExerciseSnapshot GuidedOverlaySnapshot => _hasGuidedSnapshot
        ? _guidedSnapshot
        : GuidedExerciseSnapshot.Empty;

    public string OverlayStatusText => FlowSnapshot.StatusText;

    public string OverlayStatusDetail => IsCalibrating
        ? $"Time remaining: {CalibrationSecondsRemaining}s"
        : string.Empty;

    public bool IsOverlayPrimaryCtaDisabled => IsCalibrating || _isCompletingGuided;

    public bool ShowPrimaryCalibrationPanel => FlowSnapshot.Stage == SessionFlowStage.NeedsCalibration;

    public bool ShowAdvancedCalibrationPanel => _showAdvanced
        && FlowSnapshot.Stage != SessionFlowStage.NeedsCalibration;

    public bool ShowGuidedSummaryCard => FlowSnapshot.Stage == SessionFlowStage.Summary && _guidedSummary.HasValue;

    public GuidedSessionSummary GuidedSummaryValue => _guidedSummary!.Value;

    public string AdvancedToggleText => _showAdvanced ? "Hide Advanced" : "Show Advanced";

    public string GuidedSettingsToggleText => _showGuidedSettings ? "Hide Guided Settings" : "Edit Guided Settings";

    public string ErrorMessage { get; private set; } = string.Empty;

    private SessionFlowSnapshot FlowSnapshot => SessionFlowSnapshot.Create(
        hasBaseline: HasSessionBaseline,
        isCalibrating: IsCalibrating,
        isGuidedTracking: IsGuidedTracking,
        isTracking: IsTracking,
        hasGuidedSummary: _guidedSummary.HasValue,
        isAdvancedMode: _showAdvanced);

    protected override async Task OnInitializedAsync()
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        await LoadGuidedSettingsAsync();
        await LoadBaselineAsync();
        await LoadLatestSummaryAsync();
        await LoadGuidedSummaryAsync();
    }

    private async Task LoadBaselineAsync()
    {
        _baseline = await CalibrationDataService.GetAsync(CancellationToken.None);
        if (_baseline.HasValue)
        {
            GoodHand = _baseline.Value.GoodHand;
            TargetPercent = _baseline.Value.TargetPercent;
        }

        RefreshTargets();
    }

    private async Task LoadGuidedSettingsAsync()
    {
        _guidedSettings = await GuidedSettingsDataService.GetAsync(CancellationToken.None);
        _guidedSettings = _guidedSettings.Normalize();
    }

    private async Task LoadGuidedSummaryAsync()
    {
        _guidedSummary = await GuidedSummaryDataService.GetLatestAsync(CancellationToken.None);
    }

    private void RefreshTargets()
    {
        if (_baseline.HasValue)
        {
            _targetHandAngles = _baseline.Value.MaxFlexion.Scale(TargetPercent);
            _targetAngles = _targetHandAngles.GetFinger(_guidedSettings.Finger);
            return;
        }

        _targetHandAngles = HandAngles.Empty;
        _targetAngles = JointAngles.Empty;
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
            RefreshTargets();
            await CalibrationDataService.SaveAsync(_baseline.Value, CancellationToken.None);
        }

        await InvokeAsync(StateHasChanged);
    }

    public async Task OnGuidedSettingsChanged(GuidedExerciseSettings settings)
    {
        _guidedSettings = settings.Normalize();
        RefreshTargets();
        await GuidedSettingsDataService.SaveAsync(_guidedSettings, CancellationToken.None);
        await InvokeAsync(StateHasChanged);
    }

    public Task ToggleAdvancedAsync()
    {
        _showAdvanced = !_showAdvanced;
        if (!_showAdvanced)
        {
            _showGuidedSettings = false;
        }

        return Task.CompletedTask;
    }

    public Task ToggleGuidedSettingsAsync()
    {
        _showGuidedSettings = !_showGuidedSettings;
        return Task.CompletedTask;
    }

    private Task OnPrimaryCtaAsync()
    {
        return FlowSnapshot.PrimaryAction switch
        {
            SessionFlowCtaAction.BeginCalibration => StartCalibrationAsync(),
            SessionFlowCtaAction.BeginGuidedSession => StartGuidedAsync(),
            SessionFlowCtaAction.EndSessionSave => EndSessionAndSaveAsync(),
            _ => Task.CompletedTask
        };
    }

    private Task OnSecondaryCtaAsync()
    {
        if (FlowSnapshot.SecondaryAction == SessionFlowCtaAction.CancelSession)
        {
            return CancelGuidedAsync();
        }

        return Task.CompletedTask;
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
        _trackingMode = SessionTrackingMode.Free;
        _currentAngles = _zeroAngles;
        _currentHandAngles = _zeroHandAngles;
        SessionId sessionId = SessionId.New();
        DateTimeOffset startedAtUtc = DateTimeOffset.UtcNow;
        _metricsTracker = new SessionMetricsTracker(sessionId, _targetAngles, startedAtUtc);
        _metricsSnapshot = SessionMetricsSnapshot.Empty;
        _hasMetricsSnapshot = true;
        _guidedTracker = null;
        _hasGuidedSnapshot = false;
        StateHasChanged();

        await TrackingInterop.StartTrackingAsync(_dotNetRef!, BuildOptions(GetBadHandString()));
    }

    public async Task StopTrackingAsync()
    {
        if (!IsTracking)
        {
            return;
        }

        if (_trackingMode == SessionTrackingMode.Guided)
        {
            await CancelGuidedAsync();
            return;
        }

        await TrackingInterop.StopAsync();
        await FinalizeTrackingAsync(true);
    }

    public async Task StartGuidedAsync()
    {
        if (IsTracking)
        {
            return;
        }

        if (!_baseline.HasValue)
        {
            ErrorMessage = "Calibration required before guided exercise.";
            return;
        }

        ErrorMessage = string.Empty;
        _trackingMode = SessionTrackingMode.Guided;
        _currentAngles = _zeroAngles;
        _currentHandAngles = _zeroHandAngles;
        SessionId sessionId = SessionId.New();
        DateTimeOffset startedAtUtc = DateTimeOffset.UtcNow;
        _guidedTracker = new GuidedExerciseTracker(sessionId, _guidedSettings, _targetHandAngles, startedAtUtc);
        _guidedSnapshot = GuidedExerciseSnapshot.Empty;
        _hasGuidedSnapshot = true;
        _isCompletingGuided = false;
        _metricsTracker = null;
        _hasMetricsSnapshot = false;
        StateHasChanged();

        await TrackingInterop.StartTrackingAsync(_dotNetRef!, BuildOptions(GetBadHandString()));
    }

    public async Task StopGuidedAsync()
    {
        await EndGuidedAndSaveAsync();
    }

    public async Task EndGuidedAndSaveAsync()
    {
        if (_trackingMode != SessionTrackingMode.Guided)
        {
            return;
        }

        _isCompletingGuided = true;
        await TrackingInterop.StopAsync();
        await FinalizeGuidedAsync(true);
        _isCompletingGuided = false;
    }

    public async Task CancelGuidedAsync()
    {
        if (_trackingMode != SessionTrackingMode.Guided)
        {
            return;
        }

        _isCompletingGuided = true;
        await TrackingInterop.StopAsync();
        await FinalizeGuidedAsync(false);
        _isCompletingGuided = false;
    }

    private async Task EndSessionAndSaveAsync()
    {
        if (!IsTracking)
        {
            return;
        }

        if (IsGuidedTracking)
        {
            await EndGuidedAndSaveAsync();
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
        HandAngles maxFlexion = payload.ToHandAngles();
        _baseline = new GoodHandCalibration(GoodHand, maxFlexion, TargetPercent, DateTimeOffset.UtcNow);
        RefreshTargets();

        await CalibrationDataService.SaveAsync(_baseline.Value, CancellationToken.None);

        IsCalibrating = false;
        CalibrationProgress = 1;
        await InvokeAsync(StateHasChanged);
    }

    [JSInvokable]
    public async Task OnTrackingUpdate(Tracking.HandAnglesPayload payload)
    {
        _currentHandAngles = payload.ToHandAngles();
        _currentAngles = _currentHandAngles.GetFinger(_guidedSettings.Finger);

        if (_trackingMode == SessionTrackingMode.Free && _metricsTracker is not null)
        {
            _metricsSnapshot = _metricsTracker.Update(payload.TimestampMs, _currentAngles);
            _hasMetricsSnapshot = true;
        }

        if (_trackingMode == SessionTrackingMode.Guided && _guidedTracker is not null)
        {
            _guidedSnapshot = _guidedTracker.Update(payload.TimestampMs, _currentHandAngles);
            _hasGuidedSnapshot = true;

            if (_guidedSnapshot.IsComplete)
            {
                await CompleteGuidedAsync();
                return;
            }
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
            if (_trackingMode == SessionTrackingMode.Guided)
            {
                await FinalizeGuidedAsync(false);
                return;
            }

            await FinalizeTrackingAsync(false);
            return;
        }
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

    private async Task PersistGuidedSummaryAsync()
    {
        if (_guidedTracker is null)
        {
            return;
        }

        GuidedSessionSummary summary = _guidedTracker.BuildSummary(DateTimeOffset.UtcNow, TargetPercent);
        await GuidedSummaryDataService.SaveAsync(summary, CancellationToken.None);
        await GuidedHistoryDataService.SaveAsync(summary, CancellationToken.None);
        _guidedSummary = summary;
    }

    private async Task FinalizeTrackingAsync(bool persistSummary)
    {
        if (persistSummary)
        {
            await PersistSessionSummaryAsync();
        }

        _trackingMode = SessionTrackingMode.Idle;
        _metricsTracker = null;
        await InvokeAsync(StateHasChanged);
    }

    private async Task FinalizeGuidedAsync(bool persistSummary)
    {
        if (persistSummary)
        {
            await PersistGuidedSummaryAsync();
        }

        _trackingMode = SessionTrackingMode.Idle;
        _guidedTracker = null;
        _hasGuidedSnapshot = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task CompleteGuidedAsync()
    {
        if (_isCompletingGuided || _guidedTracker is null)
        {
            return;
        }

        _isCompletingGuided = true;
        await TrackingInterop.StopAsync();
        await FinalizeGuidedAsync(true);
        _isCompletingGuided = false;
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

    private string BuildGuidedTargetDetail()
    {
        if (_guidedSettings.HandMode == GuidedHandMode.WholeHand)
        {
            string[] lines =
            [
                FormatFingerLine("Thumb", _targetHandAngles.Thumb),
                FormatFingerLine("Index", _targetHandAngles.Index),
                FormatFingerLine("Middle", _targetHandAngles.Middle),
                FormatFingerLine("Ring", _targetHandAngles.Ring),
                FormatFingerLine("Pinky", _targetHandAngles.Pinky)
            ];

            return string.Join(" | ", lines);
        }

        JointAngles target = _targetHandAngles.GetFinger(_guidedSettings.Finger);
        string fingerLabel = _guidedSettings.Finger.ToString();
        return $"{fingerLabel} {FormatJointAnglesVerbose(target)}";
    }

    private string BuildGuidedOverlayTargetDetail()
    {
        if (_guidedSettings.HandMode == GuidedHandMode.WholeHand)
        {
            return BuildGuidedTargetDetail();
        }

        JointAngles target = _targetHandAngles.GetFinger(_guidedSettings.Finger);
        return $"{_guidedSettings.Finger} {FormatAnglesCompact(target)}";
    }

    private static string FormatAnglesCompact(JointAngles angles)
    {
        string mcp = FormatAngleValue(angles.Mcp);
        string pip = FormatAngleValue(angles.Pip);
        string dip = FormatAngleValue(angles.Dip);
        return $"{mcp}/{pip}/{dip} deg";
    }

    private static string FormatJointAnglesVerbose(JointAngles angles)
    {
        string mcp = FormatAngleValue(angles.Mcp);
        string pip = FormatAngleValue(angles.Pip);
        string dip = FormatAngleValue(angles.Dip);
        return $"MCP {mcp} / PIP {pip} / DIP {dip} deg";
    }

    private static string FormatFingerLine(string label, JointAngles angles)
    {
        string compact = FormatAnglesCompact(angles);
        return $"{label} {compact}";
    }

    private static string FormatAngleValue(double value)
    {
        return value <= 0
            ? "--"
            : Math.Round(value).ToString(CultureInfo.InvariantCulture);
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
