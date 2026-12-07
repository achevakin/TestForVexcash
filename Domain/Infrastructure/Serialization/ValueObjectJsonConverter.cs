using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.SharedKernel.ValueObjects.Interfaces;

namespace Domain.Infrastructure.Serialization;

/// <summary>
/// Reads and writes a value object using the JSON representation of its underlying value.
/// </summary>
/// <typeparam name="TValueObject">The concrete value object type.</typeparam>
/// <typeparam name="TValue">The underlying value type.</typeparam>
internal sealed class ValueObjectJsonConverter<TValueObject, TValue>
    : JsonConverter<TValueObject>
    where TValueObject : IValueObject<TValue>
{
    private readonly Func<TValue, TValueObject> _create;

    /// <summary>
    /// Compiles the value object's public constructor that takes the underlying value.
    /// </summary>
    public ValueObjectJsonConverter()
    {
        var constructor = typeof(TValueObject).GetConstructor([typeof(TValue)])
            ?? throw new InvalidOperationException(
                $"{typeof(TValueObject).Name} must have a public constructor taking {typeof(TValue).Name}.");
        var value = Expression.Parameter(typeof(TValue));
        _create = Expression.Lambda<Func<TValue, TValueObject>>(Expression.New(constructor, value), value).Compile();
    }

    /// <inheritdoc />
    public override TValueObject Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        TValue? value;
        try
        {
            value = JsonSerializer.Deserialize<TValue>(ref reader, options);
        }
        catch (JsonException exception)
        {
            // Let the outer serializer attach the path to the value object in the DTO.
            throw new JsonException($"The value for {typeToConvert.Name} has an invalid JSON type.", exception);
        }

        var valueObject = _create(value!);
        if (!valueObject.IsValid)
        {
            throw new JsonException($"The value for {typeToConvert.Name} is invalid.");
        }

        return valueObject;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, TValueObject value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Value, options);
    }
}
