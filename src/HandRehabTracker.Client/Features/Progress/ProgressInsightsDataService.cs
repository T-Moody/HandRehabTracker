using System.Linq;
using HandRehabTracker.Client.Features.Session;
using HandRehabTracker.Client.Features.Session.Calibration;
using HandRehabTracker.Client.Features.Session.Guided;

namespace HandRehabTracker.Client.Features.Progress;

public sealed class ProgressInsightsDataService : IProgressInsightsDataService
{
    private readonly IGuidedSessionHistoryDataService _guidedHistoryDataService;
    private readonly ISessionCalibrationDataService _calibrationDataService;

    public ProgressInsightsDataService(
        IGuidedSessionHistoryDataService guidedHistoryDataService,
        ISessionCalibrationDataService calibrationDataService)
    {
        _guidedHistoryDataService = guidedHistoryDataService;
        _calibrationDataService = calibrationDataService;
    }

    public async ValueTask<ProgressSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<GuidedSessionSummary> sessions = await _guidedHistoryDataService.GetAllAsync(cancellationToken);
        GoodHandCalibration? baseline = await _calibrationDataService.GetAsync(cancellationToken);
        DateOnly today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToLocalTime().DateTime);

        HashSet<DateOnly> sessionDays = BuildSessionDaySet(sessions);
        Dictionary<DateOnly, double> dailyRecoveryMax = BuildDailyRecoveryMax(sessions, baseline);

        IReadOnlyList<ProgressTrendPoint> trend = BuildTrendPoints(today, dailyRecoveryMax);
        int currentStreakDays = BuildStreakDays(today, sessionDays);
        int sessionsThisWeek = CountSessionsThisWeek(today, sessions);
        (double weeklyChangePercent, bool hasWeeklyComparison) = BuildWeeklyComparison(today, dailyRecoveryMax);
        (double latestRecoveryPercent, bool hasRecovery) = BuildLatestRecovery(sessions, baseline);
        (double bestRecoveryPercent, TimeSpan bestMaxHold, int bestRepCount, bool hasPersonalBest)
            = BuildPersonalBests(sessions, baseline);

        return new ProgressSnapshot(
            trend,
            currentStreakDays,
            sessionsThisWeek,
            weeklyChangePercent,
            hasWeeklyComparison,
            latestRecoveryPercent,
            hasRecovery,
            bestRecoveryPercent,
            bestMaxHold,
            bestRepCount,
            hasPersonalBest);
    }

    private static HashSet<DateOnly> BuildSessionDaySet(IReadOnlyList<GuidedSessionSummary> sessions)
    {
        HashSet<DateOnly> days = [];
        for (int index = 0; index < sessions.Count; index++)
        {
            GuidedSessionSummary session = sessions[index];
            DateOnly day = DateOnly.FromDateTime(session.EndedAtUtc.ToLocalTime().DateTime);
            days.Add(day);
        }

        return days;
    }

    private static Dictionary<DateOnly, double> BuildDailyRecoveryMax(
        IReadOnlyList<GuidedSessionSummary> sessions,
        GoodHandCalibration? baseline)
    {
        Dictionary<DateOnly, double> dailyMax = [];
        for (int index = 0; index < sessions.Count; index++)
        {
            GuidedSessionSummary session = sessions[index];
            if (TryComputeRecoveryPercent(session, baseline, out double recoveryPercent))
            {
                DateOnly day = DateOnly.FromDateTime(session.EndedAtUtc.ToLocalTime().DateTime);
                if (dailyMax.TryGetValue(day, out double existing))
                {
                    if (recoveryPercent > existing)
                    {
                        dailyMax[day] = recoveryPercent;
                    }
                }
                else
                {
                    dailyMax[day] = recoveryPercent;
                }
            }
        }

        return dailyMax;
    }

    private static IReadOnlyList<ProgressTrendPoint> BuildTrendPoints(
        DateOnly today,
        IReadOnlyDictionary<DateOnly, double> dailyRecoveryMax)
    {
        int trendDays = ValidationConstants.ProgressTrendDays;
        List<ProgressTrendPoint> points = new(trendDays);
        DateOnly start = today.AddDays(1 - trendDays);

        for (int index = 0; index < trendDays; index++)
        {
            DateOnly day = start.AddDays(index);
            if (dailyRecoveryMax.TryGetValue(day, out double value))
            {
                points.Add(new ProgressTrendPoint(day, value, true));
            }
            else
            {
                points.Add(new ProgressTrendPoint(day, 0, false));
            }
        }

        return points;
    }

    private static int BuildStreakDays(DateOnly today, HashSet<DateOnly> sessionDays)
    {
        if (sessionDays.Count == 0)
        {
            return 0;
        }

        DateOnly earliest = sessionDays.Min();
        int maxLookback = today.DayNumber - earliest.DayNumber + 1;
        if (maxLookback <= 0)
        {
            return 0;
        }

        int streak = 0;
        bool keepCounting = true;
        for (int offset = 0; offset < maxLookback && keepCounting; offset++)
        {
            DateOnly day = today.AddDays(-offset);
            if (sessionDays.Contains(day))
            {
                streak += 1;
            }
            else
            {
                keepCounting = false;
            }
        }

        return streak;
    }

    private static int CountSessionsThisWeek(DateOnly today, IReadOnlyList<GuidedSessionSummary> sessions)
    {
        DateOnly start = today.AddDays(1 - ValidationConstants.ProgressTrendDays);
        int count = 0;
        for (int index = 0; index < sessions.Count; index++)
        {
            GuidedSessionSummary session = sessions[index];
            DateOnly day = DateOnly.FromDateTime(session.EndedAtUtc.ToLocalTime().DateTime);
            if (day >= start && day <= today)
            {
                count += 1;
            }
        }

        return count;
    }

    private static (double WeeklyChangePercent, bool HasWeeklyComparison) BuildWeeklyComparison(
        DateOnly today,
        IReadOnlyDictionary<DateOnly, double> dailyRecoveryMax)
    {
        int trendDays = ValidationConstants.ProgressTrendDays;
        int comparisonDays = ValidationConstants.ProgressComparisonDays;
        DateOnly currentStart = today.AddDays(1 - trendDays);
        DateOnly currentEnd = today;
        DateOnly previousStart = currentStart.AddDays(-comparisonDays);
        DateOnly previousEnd = currentStart.AddDays(-1);

        List<double> currentValues = CollectDailyValues(dailyRecoveryMax, currentStart, currentEnd);
        List<double> previousValues = CollectDailyValues(dailyRecoveryMax, previousStart, previousEnd);
        if (currentValues.Count == 0 || previousValues.Count == 0)
        {
            return (0, false);
        }

        double currentAverage = currentValues.Sum() / currentValues.Count;
        double previousAverage = previousValues.Sum() / previousValues.Count;
        double change = currentAverage - previousAverage;
        return (change, true);
    }

    private static List<double> CollectDailyValues(
        IReadOnlyDictionary<DateOnly, double> dailyRecoveryMax,
        DateOnly start,
        DateOnly end)
    {
        int totalDays = end.DayNumber - start.DayNumber + 1;
        List<double> values = [];
        for (int index = 0; index < totalDays; index++)
        {
            DateOnly day = start.AddDays(index);
            if (dailyRecoveryMax.TryGetValue(day, out double value))
            {
                values.Add(value);
            }
        }

        return values;
    }

    private static (double LatestRecoveryPercent, bool HasRecovery) BuildLatestRecovery(
        IReadOnlyList<GuidedSessionSummary> sessions,
        GoodHandCalibration? baseline)
    {
        GuidedSessionSummary? latest = null;
        for (int index = 0; index < sessions.Count; index++)
        {
            GuidedSessionSummary session = sessions[index];
            if (!latest.HasValue || session.EndedAtUtc > latest.Value.EndedAtUtc)
            {
                latest = session;
            }
        }

        if (latest.HasValue && TryComputeRecoveryPercent(latest.Value, baseline, out double recoveryPercent))
        {
            return (recoveryPercent, true);
        }

        return (0, false);
    }

    private static (double BestRecoveryPercent, TimeSpan BestMaxHold, int BestRepCount, bool HasPersonalBest)
        BuildPersonalBests(
            IReadOnlyList<GuidedSessionSummary> sessions,
            GoodHandCalibration? baseline)
    {
        bool hasSessions = sessions.Count > 0;
        double bestRecovery = 0;
        bool hasRecoveryBest = false;
        TimeSpan bestMaxHold = TimeSpan.Zero;
        int bestRepCount = 0;

        for (int index = 0; index < sessions.Count; index++)
        {
            GuidedSessionSummary session = sessions[index];
            if (session.MaxHold > bestMaxHold)
            {
                bestMaxHold = session.MaxHold;
            }

            if (session.RepCount > bestRepCount)
            {
                bestRepCount = session.RepCount;
            }

            if (TryComputeRecoveryPercent(session, baseline, out double recoveryPercent))
            {
                if (!hasRecoveryBest || recoveryPercent > bestRecovery)
                {
                    bestRecovery = recoveryPercent;
                    hasRecoveryBest = true;
                }
            }
        }

        return (bestRecovery, bestMaxHold, bestRepCount, hasSessions);
    }

    private static bool TryComputeRecoveryPercent(
        GuidedSessionSummary summary,
        GoodHandCalibration? baseline,
        out double recoveryPercent)
    {
        recoveryPercent = 0;
        if (!baseline.HasValue)
        {
            return false;
        }

        List<double> ratios = [];
        HandAngles baselineAngles = baseline.Value.MaxFlexion;
        if (summary.Settings.HandMode == GuidedHandMode.WholeHand)
        {
            AddJointRatios(ratios, baselineAngles.Thumb, summary.MaxBend.Thumb);
            AddJointRatios(ratios, baselineAngles.Index, summary.MaxBend.Index);
            AddJointRatios(ratios, baselineAngles.Middle, summary.MaxBend.Middle);
            AddJointRatios(ratios, baselineAngles.Ring, summary.MaxBend.Ring);
            AddJointRatios(ratios, baselineAngles.Pinky, summary.MaxBend.Pinky);
        }
        else
        {
            JointAngles baselineFinger = baselineAngles.GetFinger(summary.Settings.Finger);
            JointAngles maxFinger = summary.MaxBend.GetFinger(summary.Settings.Finger);
            AddJointRatios(ratios, baselineFinger, maxFinger);
        }

        if (ratios.Count == 0)
        {
            return false;
        }

        double total = 0;
        for (int index = 0; index < ratios.Count; index++)
        {
            total += ratios[index];
        }

        recoveryPercent = total / ratios.Count;
        return true;
    }

    private static void AddJointRatios(List<double> ratios, JointAngles baseline, JointAngles observed)
    {
        if (baseline.Mcp > 0)
        {
            ratios.Add(observed.Mcp / baseline.Mcp);
        }

        if (baseline.Pip > 0)
        {
            ratios.Add(observed.Pip / baseline.Pip);
        }

        if (baseline.Dip > 0)
        {
            ratios.Add(observed.Dip / baseline.Dip);
        }
    }
}
