using Domain.DynamicSettings.Application.Exceptions;
using Domain.DynamicSettings.Application.Models.Input;

namespace Domain.DynamicSettings.Application.UseCases.Interfaces;

/// <summary>
/// Updates the application's dynamic settings.
/// </summary>
public interface IDynamicSettingsWriter
{
    /// <summary>
    /// Applies the requested changes to the current settings and saves the result as the new active version.
    /// </summary>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="DynamicSettingsBusyException">A settings operation is already in progress.</exception>
    Task UpdateAsync(DynamicSettingsPatchRequest request, CancellationToken cancellationToken);
}
