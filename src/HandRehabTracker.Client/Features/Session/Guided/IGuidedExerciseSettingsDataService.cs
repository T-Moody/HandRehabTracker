namespace HandRehabTracker.Client.Features.Session.Guided;

public interface IGuidedExerciseSettingsDataService
{
    ValueTask<GuidedExerciseSettings> GetAsync(CancellationToken cancellationToken);
    ValueTask SaveAsync(GuidedExerciseSettings settings, CancellationToken cancellationToken);
}
