using AeroLab.Core.Aerodynamics;

namespace AeroLab.Core.Abstractions;

public interface IRunRepository
{
    Task SaveAsync(Run run, CancellationToken cancellationToken = default);

    Task<Run?> LoadAsync(Guid runId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> ListRunIdsAsync(CancellationToken cancellationToken = default);
}
