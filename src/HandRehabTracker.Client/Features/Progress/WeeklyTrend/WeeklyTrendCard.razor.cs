using System.Globalization;
using System.Linq;
using HandRehabTracker.Client.Features.Progress;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Progress.WeeklyTrend;

public partial class WeeklyTrendCard
{
    private double _maxValue;

    [Parameter]
    public IReadOnlyList<ProgressTrendPoint> Trend { get; set; } = Array.Empty<ProgressTrendPoint>();

    public bool HasData => Trend.Any(point => point.HasData);

    protected override void OnParametersSet()
    {
        _maxValue = 0;
        for (int index = 0; index < Trend.Count; index++)
        {
            double value = Trend[index].RecoveryPercent;
            if (value > _maxValue)
            {
                _maxValue = value;
            }
        }
    }

    private static string GetDayLabel(ProgressTrendPoint point)
    {
        DateTime date = point.Date.ToDateTime(TimeOnly.MinValue);
        return date.ToString("ddd", CultureInfo.CurrentCulture);
    }

    private string GetBarStyle(ProgressTrendPoint point)
    {
        double heightPercent = 0;
        if (_maxValue > 0 && point.HasData)
        {
            heightPercent = point.RecoveryPercent / _maxValue * 100;
        }

        heightPercent = Math.Clamp(heightPercent, 0, 100);
        string heightText = heightPercent.ToString("0", CultureInfo.InvariantCulture);
        return $"height: {heightText}%;";
    }
}
