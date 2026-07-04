namespace HandRehabTracker.Client.Features.Session;

public enum SessionFlowCtaAction
{
    BeginCalibration,
    BeginGuidedSession,
    EndSessionSave,
    CancelSession
}

public readonly record struct SessionFlowSnapshot(
    bool HasBaseline,
    bool IsCalibrating,
    bool IsGuidedTracking,
    bool IsTracking,
    bool HasGuidedSummary,
    bool IsAdvancedMode)
{
    public static SessionFlowSnapshot Empty => new(false, false, false, false, false, false);

    public static SessionFlowSnapshot Create(
        bool hasBaseline,
        bool isCalibrating,
        bool isGuidedTracking,
        bool isTracking,
        bool hasGuidedSummary,
        bool isAdvancedMode)
    {
        return new SessionFlowSnapshot(
            hasBaseline,
            isCalibrating,
            isGuidedTracking,
            isTracking,
            hasGuidedSummary,
            isAdvancedMode);
    }

    public SessionFlowStage Stage
    {
        get
        {
            if (IsGuidedTracking)
            {
                return SessionFlowStage.Guiding;
            }

            if (IsTracking)
            {
                return SessionFlowStage.Advanced;
            }

            if (IsCalibrating || !HasBaseline)
            {
                return SessionFlowStage.NeedsCalibration;
            }

            if (HasGuidedSummary)
            {
                return SessionFlowStage.Summary;
            }

            return IsAdvancedMode
                ? SessionFlowStage.Advanced
                : SessionFlowStage.ReadyToGuide;
        }
    }

    public SessionFlowCtaAction PrimaryAction => Stage switch
    {
        SessionFlowStage.NeedsCalibration => SessionFlowCtaAction.BeginCalibration,
        SessionFlowStage.ReadyToGuide => SessionFlowCtaAction.BeginGuidedSession,
        SessionFlowStage.Guiding => SessionFlowCtaAction.EndSessionSave,
        SessionFlowStage.Summary => SessionFlowCtaAction.BeginGuidedSession,
        SessionFlowStage.Advanced => IsTracking
            ? SessionFlowCtaAction.EndSessionSave
            : SessionFlowCtaAction.BeginGuidedSession,
        _ => SessionFlowCtaAction.BeginGuidedSession
    };

    public string PrimaryCtaLabel => PrimaryAction switch
    {
        SessionFlowCtaAction.BeginCalibration => "Begin Calibration",
        SessionFlowCtaAction.BeginGuidedSession => "Begin Guided Session",
        SessionFlowCtaAction.EndSessionSave => "End Session (Save)",
        _ => "Begin Guided Session"
    };

    public bool ShowSecondaryCta => IsAdvancedMode && IsGuidedTracking;

    public SessionFlowCtaAction? SecondaryAction => ShowSecondaryCta
        ? SessionFlowCtaAction.CancelSession
        : null;

    public string SecondaryCtaLabel => ShowSecondaryCta ? "Cancel Session" : string.Empty;

    public string StatusText
    {
        get
        {
            if (IsCalibrating)
            {
                return "Calibrating";
            }

            if (!HasBaseline)
            {
                return "Calibration needed";
            }

            if (IsGuidedTracking)
            {
                return "Guided live";
            }

            if (IsTracking)
            {
                return "Free tracking";
            }

            if (HasGuidedSummary)
            {
                return "Session saved";
            }

            return "Ready to guide";
        }
    }
}
