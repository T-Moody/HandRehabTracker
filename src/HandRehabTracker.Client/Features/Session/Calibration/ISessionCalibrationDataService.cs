namespace HandRehabTracker.Client.Features.Session.Calibration;

public interface ISessionCalibrationDataService
{
    ValueTask<GoodHandCalibration?> GetAsync(CancellationToken cancellationToken);
    ValueTask SaveAsync(GoodHandCalibration baseline, CancellationToken cancellationToken);
    ValueTask ClearAsync(CancellationToken cancellationToken);
}
