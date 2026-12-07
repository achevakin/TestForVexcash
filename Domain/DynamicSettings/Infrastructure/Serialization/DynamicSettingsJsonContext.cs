using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Infrastructure.Serialization;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Infrastructure.Serialization;

/// <summary>
/// Supplies generated JSON metadata for the full settings snapshot.
/// </summary>
[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(DynamicSettingsModel), TypeInfoPropertyName = "DynamicSettings")]
internal sealed partial class DynamicSettingsJsonContext : JsonSerializerContext
{
    /// <summary>
    /// The JSON context for persisted settings snapshots.
    /// </summary>
    internal static readonly DynamicSettingsJsonContext Snapshot = new(new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { ValueObjectJsonConverterFactory.Instance },
    });
}
