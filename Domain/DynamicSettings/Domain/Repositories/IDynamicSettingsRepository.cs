using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Domain.Repositories;

/// <summary>
/// Stores complete snapshots of dynamic settings and tracks the active version.
/// </summary>
internal interface IDynamicSettingsRepository
{
    /// <summary>
    /// Gets the active settings snapshot.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active settings, or null if no version is active.</returns>
    Task<DynamicSettingsModel?> GetOrDefaultAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Saves a new active version and deactivates the previous one in the same transaction.
    /// </summary>
    /// <param name="settings">The complete snapshot to save.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task SaveAsync(DynamicSettingsModel settings, CancellationToken cancellationToken);
}
