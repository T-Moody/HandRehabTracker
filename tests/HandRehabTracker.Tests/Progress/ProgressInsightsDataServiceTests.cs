using System.Linq;
using HandRehabTracker.Client.Features.Progress;
using HandRehabTracker.Client.Features.Session;
using HandRehabTracker.Client.Features.Session.Calibration;
using HandRehabTracker.Client.Features.Session.Guided;
using Xunit;

namespace HandRehabTracker.Tests.Progress;

public sealed class ProgressInsightsDataServiceTests
{
    [Fact]
    public async Task GetSnapshotAsync_NoSessions_ReturnsEmptyValues()
    {
        IGuidedSessionHistoryDataService guidedHistory = new FakeGuidedSessionHistoryDataService([]);
        ISessionCalibrationDataService calibration = new FakeSessionCalibrationDataService(null);
        ProgressInsightsDataService service = new(guidedHistory, calibration);

        ProgressSnapshot snapshot = await service.GetSnapshotAsync(CancellationToken.None);

        Assert.Equal(ValidationConstants.ProgressTrendDays, snapshot.Trend.Count);
        Assert.Equal(0, snapshot.CurrentStreakDays);
        Assert.Equal(0, snapshot.SessionsThisWeek);
        Assert.False(snapshot.HasRecovery);
        Assert.False(snapshot.HasPersonalBest);
        Assert.False(snapshot.HasWeeklyComparison);
        Assert.DoesNotContain(snapshot.Trend, point => point.HasData);
    }

    [Fact]
    public async Task GetSnapshotAsync_WithConsecutiveSessions_ComputesStreakAndRecovery()
    {
        DateOnly today = GetLocalToday();
        GoodHandCalibration baseline = BuildBaseline(100);
        IReadOnlyList<GuidedSessionSummary> sessions =
        [
            BuildSession(today, baseline, 0.6, 6),
            BuildSession(today.AddDays(-1), baseline, 0.5, 5)
        ];

        IGuidedSessionHistoryDataService guidedHistory = new FakeGuidedSessionHistoryDataService(sessions);
        ISessionCalibrationDataService calibration = new FakeSessionCalibrationDataService(baseline);
        ProgressInsightsDataService service = new(guidedHistory, calibration);

        ProgressSnapshot snapshot = await service.GetSnapshotAsync(CancellationToken.None);

        Assert.True(snapshot.HasRecovery);
        Assert.Equal(2, snapshot.CurrentStreakDays);
        Assert.Equal(2, snapshot.SessionsThisWeek);
        Assert.Equal(0.6, snapshot.LatestRecoveryPercent, 3);
        Assert.True(snapshot.HasPersonalBest);
        Assert.Equal(6, snapshot.BestRepCount);
    }

    [Fact]
    public async Task GetSnapshotAsync_WithPreviousWeekData_ComputesWeeklyChange()
    {
        DateOnly today = GetLocalToday();
        GoodHandCalibration baseline = BuildBaseline(100);
        DateOnly previousWeekDay = today.AddDays(-ValidationConstants.ProgressTrendDays);
        IReadOnlyList<GuidedSessionSummary> sessions =
        [
            BuildSession(today, baseline, 0.8, 8),
            BuildSession(previousWeekDay, baseline, 0.4, 4)
        ];

        IGuidedSessionHistoryDataService guidedHistory = new FakeGuidedSessionHistoryDataService(sessions);
        ISessionCalibrationDataService calibration = new FakeSessionCalibrationDataService(baseline);
        ProgressInsightsDataService service = new(guidedHistory, calibration);

        ProgressSnapshot snapshot = await service.GetSnapshotAsync(CancellationToken.None);

        Assert.True(snapshot.HasWeeklyComparison);
        Assert.True(snapshot.WeeklyChangePercent > 0);
    }

    private static GoodHandCalibration BuildBaseline(double angle)
    {
        HandAngles maxFlexion = BuildUniformHandAngles(angle);
        return new GoodHandCalibration(HandSide.Right, maxFlexion, ValidationConstants.DefaultTargetPercent, DateTimeOffset.UtcNow);
    }

    private static GuidedSessionSummary BuildSession(
        DateOnly day,
        GoodHandCalibration baseline,
        double ratio,
        int repCount)
    {
        double angle = baseline.MaxFlexion.Index.Mcp * ratio;
        JointAngles maxFinger = new(angle, angle, angle);
        HandAngles maxBend = BuildSingleFingerAngles(FingerName.Index, maxFinger);
        DateTimeOffset endedAtUtc = BuildUtcFromLocalDay(day);
        DateTimeOffset startedAtUtc = endedAtUtc.AddMinutes(-5);
        GuidedExerciseSettings settings = new(
            GuidedHandMode.SingleFinger,
            FingerName.Index,
            ValidationConstants.DefaultGuidedHoldSeconds,
            ValidationConstants.DefaultGuidedRepGoal);
        HandAngles targetAngles = baseline.MaxFlexion.Scale(ValidationConstants.DefaultTargetPercent);

        return new GuidedSessionSummary(
            SessionId.New(),
            settings,
            startedAtUtc,
            endedAtUtc,
            TimeSpan.FromMinutes(5),
            repCount,
            TimeSpan.FromSeconds(ValidationConstants.DefaultGuidedHoldSeconds),
            targetAngles,
            ValidationConstants.DefaultTargetPercent,
            maxBend);
    }

    private static HandAngles BuildUniformHandAngles(double angle)
    {
        JointAngles joints = new(angle, angle, angle);
        return new HandAngles(joints, joints, joints, joints, joints);
    }

    private static HandAngles BuildSingleFingerAngles(FingerName finger, JointAngles fingerAngles)
    {
        JointAngles empty = JointAngles.Empty;
        return finger switch
        {
            FingerName.Thumb => new HandAngles(fingerAngles, empty, empty, empty, empty),
            FingerName.Index => new HandAngles(empty, fingerAngles, empty, empty, empty),
            FingerName.Middle => new HandAngles(empty, empty, fingerAngles, empty, empty),
            FingerName.Ring => new HandAngles(empty, empty, empty, fingerAngles, empty),
            FingerName.Pinky => new HandAngles(empty, empty, empty, empty, fingerAngles),
            _ => new HandAngles(empty, fingerAngles, empty, empty, empty)
        };
    }

    private static DateOnly GetLocalToday()
    {
        DateTimeOffset localNow = DateTimeOffset.UtcNow.ToLocalTime();
        return DateOnly.FromDateTime(localNow.DateTime);
    }

    private static DateTimeOffset BuildUtcFromLocalDay(DateOnly day)
    {
        DateTimeOffset localNow = DateTimeOffset.UtcNow.ToLocalTime();
        TimeSpan offset = localNow.Offset;
        DateTime localDateTime = day.ToDateTime(new TimeOnly(12, 0));
        DateTimeOffset localTime = new(localDateTime, offset);
        return localTime.ToUniversalTime();
    }

    private sealed class FakeGuidedSessionHistoryDataService : IGuidedSessionHistoryDataService
    {
        private readonly IReadOnlyList<GuidedSessionSummary> _sessions;

        public FakeGuidedSessionHistoryDataService(IReadOnlyList<GuidedSessionSummary> sessions)
        {
            _sessions = sessions;
        }

        public ValueTask SaveAsync(GuidedSessionSummary summary, CancellationToken cancellationToken)
        {
            return ValueTask.CompletedTask;
        }

        public ValueTask<GuidedSessionSummary?> GetLatestAsync(CancellationToken cancellationToken)
        {
            GuidedSessionSummary? latest = null;
            for (int index = 0; index < _sessions.Count; index++)
            {
                GuidedSessionSummary session = _sessions[index];
                if (!latest.HasValue || session.EndedAtUtc > latest.Value.EndedAtUtc)
                {
                    latest = session;
                }
            }

            return ValueTask.FromResult(latest);
        }

        public ValueTask<IReadOnlyList<GuidedSessionSummary>> GetAllAsync(CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(_sessions);
        }
    }

    private sealed class FakeSessionCalibrationDataService : ISessionCalibrationDataService
    {
        private readonly GoodHandCalibration? _baseline;

        public FakeSessionCalibrationDataService(GoodHandCalibration? baseline)
        {
            _baseline = baseline;
        }

        public ValueTask<GoodHandCalibration?> GetAsync(CancellationToken cancellationToken)
        {
            return ValueTask.FromResult(_baseline);
        }

        public ValueTask SaveAsync(GoodHandCalibration baseline, CancellationToken cancellationToken)
        {
            return ValueTask.CompletedTask;
        }

        public ValueTask ClearAsync(CancellationToken cancellationToken)
        {
            return ValueTask.CompletedTask;
        }
    }
}
