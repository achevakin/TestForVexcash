using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Api.Serialization;

/// <summary>
/// Configures JSON serialization and validation metadata for HTTP endpoints.
/// </summary>
internal static class SerializationForStartup
{
    /// <summary>
    /// Registers value object conversion and JSON property names for validation errors.
    /// </summary>
    /// <param name="mvcBuilder">The MVC builder to configure.</param>
    public static void AddApiSerialization(this IMvcBuilder mvcBuilder)
    {
        var converterFactory = new ValueObjectJsonConverterFactory();

        mvcBuilder
            .AddMvcOptions(options => options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(converterFactory));

        mvcBuilder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(converterFactory));
    }
}
