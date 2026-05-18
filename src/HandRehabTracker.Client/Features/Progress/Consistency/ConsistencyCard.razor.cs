using HandRehabTracker.Client.Features.Session;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Progress.Consistency;

public partial class ConsistencyCard
{
    [Parameter]
    public int CurrentStreakDays { get; set; }

    [Parameter]
    public int SessionsThisWeek { get; set; }

    public string StreakText => CurrentStreakDays == 1
        ? "1 day streak"
        : $"{CurrentStreakDays} day streak";

    public string SessionsThisWeekText => $"{SessionsThisWeek} sessions in last {ValidationConstants.ProgressTrendDays} days";

    public double ProgressPercent
    {
        get
        {
            double ratio = (double)SessionsThisWeek / ValidationConstants.ProgressTrendDays;
            double percent = ratio * 100;
            return Math.Clamp(percent, 0, 100);
        }
    }
}
