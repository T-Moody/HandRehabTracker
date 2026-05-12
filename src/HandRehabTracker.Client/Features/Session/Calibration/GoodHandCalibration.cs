using HandRehabTracker.Client.Features.Session;

namespace HandRehabTracker.Client.Features.Session.Calibration;

public readonly record struct GoodHandCalibration(
    HandSide GoodHand,
    JointAngles MaxFlexion,
    double TargetPercent,
    DateTimeOffset CalibratedAt);
