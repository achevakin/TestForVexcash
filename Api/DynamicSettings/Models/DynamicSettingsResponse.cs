namespace Api.DynamicSettings.Models;

/// <summary>
/// Holds the dynamic settings exposed by the read endpoint.
/// </summary>
/// <param name="MessageBird">The MessageBird sending and retry settings.</param>
public sealed record DynamicSettingsResponse(MessageBirdSettingsResponse MessageBird);
