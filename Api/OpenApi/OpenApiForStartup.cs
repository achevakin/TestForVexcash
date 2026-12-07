using Api.DynamicSettings.Controllers;
using Domain.Infrastructure.Serialization;
using Domain.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Api.OpenApi;

/// <summary>
/// Configures the OpenAPI document for the HTTP API.
/// </summary>
internal static class OpenApiForStartup
{
    /// <summary>
    /// Registers OpenAPI and describes value objects using their underlying JSON types.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    public static void AddApiOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddSchemaTransformer(DescribeValueObjectAsync);
            options.AddOperationTransformer(DescribeMergePatchRequestAsync);
        });
    }

    /// <summary>
    /// Uses the declared merge patch media type when OpenAPI falls back to generic JSON.
    /// </summary>
    private static Task DescribeMergePatchRequestAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        const string mediaType = DynamicSettingsController.MergePatchMediaType;
        var consumes = context.Description.ActionDescriptor.EndpointMetadata.OfType<ConsumesAttribute>();
        if (consumes.Any(attribute => attribute.ContentTypes.Contains(mediaType))
            && operation.RequestBody?.Content is { } content
            && content.Remove("application/json", out var jsonContent))
        {
            content.TryAdd(mediaType, jsonContent);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Exposes the OpenAPI document and enables Swagger UI in development.
    /// </summary>
    /// <param name="app">The API host.</param>
    public static void UseApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi();

        app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "TestForVexcash API v1"));
    }

    /// <summary>
    /// Applies the underlying value's schema to a value object.
    /// </summary>
    /// <param name="schema">The schema for the value object.</param>
    /// <param name="context">The type information and schema generation context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    private static async Task DescribeValueObjectAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (ValueObjectJsonConverterFactory.GetValueType(context.JsonTypeInfo.Type) is { } valueType)
        {
            var valueSchema = await context.GetOrCreateSchemaAsync(valueType, cancellationToken: cancellationToken);
            schema.Type = valueSchema.Type;
            schema.Format = valueSchema.Format;
            schema.AllOf = [valueSchema];
        }

        if (context.JsonTypeInfo.Type == typeof(PhoneNumber))
        {
            schema.MinLength = 1;
            schema.MaxLength = PhoneNumber.MaxLength;
            schema.Pattern = "^[1-9][0-9]*$";
        }
    }
}
