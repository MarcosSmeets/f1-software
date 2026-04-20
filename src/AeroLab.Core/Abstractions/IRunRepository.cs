using AeroLab.Core.Aerodynamics;

namespace AeroLab.Core.Abstractions;

/// <summary>Persistence contract for <see cref="Run"/> aggregates.</summary>
public interface IRunRepository
{
    /// <summary>Persists a run, overwriting any existing entry with the same id.</summary>
    Task SaveAsync(Run run, CancellationToken cancellationToken = default);

    /// <summary>Loads a run by id, returning <c>null</c> if absent.</summary>
    Task<Run?> LoadAsync(Guid runId, CancellationToken cancellationToken = default);

    /// <summary>Lists all run ids known to the repository.</summary>
    Task<IReadOnlyList<Guid>> ListRunIdsAsync(CancellationToken cancellationToken = default);
}
