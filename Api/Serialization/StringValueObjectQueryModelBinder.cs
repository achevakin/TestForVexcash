using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;

namespace Api.Serialization;

/// <summary>
/// Deserializes string-backed query parameters using the configured MVC JSON converters.
/// </summary>
/// <param name="jsonOptions">The JSON options configured for MVC.</param>
internal sealed class StringValueObjectQueryModelBinder(IOptions<JsonOptions> jsonOptions) : IModelBinder
{
    /// <inheritdoc />
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (value == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
        try
        {
            var serializerOptions = jsonOptions.Value.JsonSerializerOptions;
            var json = JsonSerializer.SerializeToElement(value.FirstValue, serializerOptions);
            var model = json.Deserialize(bindingContext.ModelType, serializerOptions);
            bindingContext.Result = ModelBindingResult.Success(model);
        }
        catch (JsonException exception)
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, exception.Message);
        }

        return Task.CompletedTask;
    }
}
