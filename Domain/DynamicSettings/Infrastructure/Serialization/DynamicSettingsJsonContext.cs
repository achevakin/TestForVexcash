using System.Text.Json.Serialization;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Infrastructure.Serialization;

/// <summary>
/// Supplies generated JSON metadata for the full settings snapshot.
/// </summary>
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DynamicSettingsModel), TypeInfoPropertyName = "DynamicSettings")]
internal sealed partial class DynamicSettingsJsonContext : JsonSerializerContext;
