using System.Text.Json;
using System.Text.Json.Serialization;
using Api.DynamicSettings.Controllers;
using Domain.Infrastructure.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Net.Http.Headers;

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
        mvcBuilder
            .AddMvcOptions(options => options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
            .AddJsonOptions(options => AddValueObjectConverter(options.JsonSerializerOptions));

        mvcBuilder.Services.ConfigureHttpJsonOptions(options => AddValueObjectConverter(options.SerializerOptions));
        mvcBuilder.Services.AddOptions<MvcOptions>()
            .Configure<ILogger<SystemTextJsonInputFormatter>>(ConfigureMergePatchInput);
    }

    /// <summary>
    /// Rejects unknown JSON properties at every level of a merge patch request.
    /// </summary>
    private static void ConfigureMergePatchInput(MvcOptions options, ILogger<SystemTextJsonInputFormatter> logger)
    {
        var jsonOptions = new JsonOptions();
        AddValueObjectConverter(jsonOptions.JsonSerializerOptions);
        jsonOptions.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;

        var formatter = new SystemTextJsonInputFormatter(jsonOptions, logger);
        formatter.SupportedMediaTypes.Clear();
        formatter.SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse(DynamicSettingsController.MergePatchMediaType));
        options.InputFormatters.Insert(0, formatter);
    }

    /// <summary>
    /// Enables the shared JSON representation for value objects.
    /// </summary>
    private static void AddValueObjectConverter(JsonSerializerOptions options)
    {
        options.Converters.Add(ValueObjectJsonConverterFactory.Instance);
    }
}
