using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Application.Models.Input;

/// <summary>
/// Contains the settings changes supplied in a PATCH request.
/// </summary>
/// <remarks>
/// Define validation on the request members. Omitted members preserve their current values.
/// Track member presence when explicit null has a different meaning from omission.
/// </remarks>
public sealed record DynamicSettingsPatchRequest
{
    /// <summary>
    /// The changes to the MessageBird integration settings. A null value preserves the section.
    /// </summary>
    public MessageBirdSettingsPatchRequest? MessageBird { get; init; }

    /// <summary>
    /// Maps the supplied changes onto the current immutable snapshot.
    /// </summary>
    /// <param name="settings">The current settings snapshot.</param>
    /// <returns>The settings snapshot with the requested changes applied.</returns>
    internal DynamicSettingsModel ApplyTo(DynamicSettingsModel settings)
    {
        return MessageBird is null
            ? settings
            : settings with { MessageBird = MessageBird.ApplyTo(settings.MessageBird) };
    }
}
