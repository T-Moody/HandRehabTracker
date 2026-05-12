using HandRehabTracker.Client.Features.Session;
using Microsoft.AspNetCore.Components;

namespace HandRehabTracker.Client.Features.Session.Intro;

public partial class SessionIntro
{
    [Parameter]
    public HandSide GoodHand { get; set; }

    [Parameter]
    public double TargetPercent { get; set; }

    public string TargetPercentText => $"{TargetPercent:P0}";
}
