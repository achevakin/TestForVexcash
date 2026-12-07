namespace Domain.DynamicSettings.Domain.Models;

/// <summary>
/// Represents an immutable snapshot of all dynamic settings.
/// </summary>
public sealed record DynamicSettings
{
    /// <summary>
    /// The settings for the MessageBird SMS integration.
    /// </summary>
    public MessageBirdSettings MessageBird { get; init; } = new();
}
