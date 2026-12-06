using Domain.DynamicSettings.Application.Exceptions;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Application.UseCases.Interfaces;

/// <summary>
/// Reads the application's dynamic settings.
/// </summary>
public interface IDynamicSettingsReader
{
    /// <summary>
    /// Gets the current immutable settings snapshot, using defaults if no version has been saved.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current settings snapshot.</returns>
    /// <exception cref="DynamicSettingsBusyException">The cache is empty and a settings operation is already in progress.</exception>
    ValueTask<DynamicSettingsModel> GetAsync(CancellationToken cancellationToken);
}
