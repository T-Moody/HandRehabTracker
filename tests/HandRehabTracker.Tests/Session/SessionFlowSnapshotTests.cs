using HandRehabTracker.Client.Features.Session;
using Xunit;

namespace HandRehabTracker.Tests.Session;

public sealed class SessionFlowSnapshotTests
{
    [Fact]
    public void Create_NoBaseline_NotCalibrating_ReturnsNeedsCalibration()
    {
        SessionFlowSnapshot snapshot = SessionFlowSnapshot.Create(
            hasBaseline: false,
            isCalibrating: false,
            isGuidedTracking: false,
            isTracking: false,
            hasGuidedSummary: false,
            isAdvancedMode: false);

        Assert.Equal(SessionFlowStage.NeedsCalibration, snapshot.Stage);
        Assert.Equal("Begin Calibration", snapshot.PrimaryCtaLabel);
    }

    [Fact]
    public void Create_BaselineReady_NotTracking_ReturnsReadyToGuide()
    {
        SessionFlowSnapshot snapshot = SessionFlowSnapshot.Create(
            hasBaseline: true,
            isCalibrating: false,
            isGuidedTracking: false,
            isTracking: false,
            hasGuidedSummary: false,
            isAdvancedMode: false);

        Assert.Equal(SessionFlowStage.ReadyToGuide, snapshot.Stage);
        Assert.Equal("Begin Guided Session", snapshot.PrimaryCtaLabel);
    }

    [Fact]
    public void Create_GuidedTracking_ReturnsGuiding()
    {
        SessionFlowSnapshot snapshot = SessionFlowSnapshot.Create(
            hasBaseline: true,
            isCalibrating: false,
            isGuidedTracking: true,
            isTracking: true,
            hasGuidedSummary: false,
            isAdvancedMode: false);

        Assert.Equal(SessionFlowStage.Guiding, snapshot.Stage);
        Assert.Equal("End Session (Save)", snapshot.PrimaryCtaLabel);
    }

    [Fact]
    public void Create_SummaryPresent_NotTracking_ReturnsSummary()
    {
        SessionFlowSnapshot snapshot = SessionFlowSnapshot.Create(
            hasBaseline: true,
            isCalibrating: false,
            isGuidedTracking: false,
            isTracking: false,
            hasGuidedSummary: true,
            isAdvancedMode: false);

        Assert.Equal(SessionFlowStage.Summary, snapshot.Stage);
        Assert.Equal("Begin Guided Session", snapshot.PrimaryCtaLabel);
    }
}
