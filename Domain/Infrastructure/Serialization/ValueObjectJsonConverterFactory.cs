using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.SharedKernel.ValueObjects.Interfaces;

namespace Domain.Infrastructure.Serialization;

/// <summary>
/// Creates JSON converters for concrete implementations of <see cref="IValueObject{T}"/>.
/// </summary>
public sealed class ValueObjectJsonConverterFactory : JsonConverterFactory
{
    /// <summary>
    /// The shared converter factory for JSON serialization of value objects.
    /// </summary>
    public static readonly ValueObjectJsonConverterFactory Instance = new();

    private ValueObjectJsonConverterFactory()
    {
    }

    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
    {
        return GetValueType(typeToConvert) is not null;
    }

    /// <inheritdoc />
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var valueType = GetValueType(typeToConvert)
            ?? throw new InvalidOperationException($"{typeToConvert.Name} is not a concrete value object.");
        var converterType = typeof(ValueObjectJsonConverter<,>).MakeGenericType(typeToConvert, valueType);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    /// <summary>
    /// Finds the underlying type declared by the value object interface.
    /// </summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns>The underlying value type or <see langword="null"/> for other types.</returns>
    public static Type? GetValueType(Type type)
    {
        if (type.IsAbstract)
        {
            return null;
        }

        var valueObjectInterface = type.GetInterfaces().SingleOrDefault(
            interfaceType => interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == typeof(IValueObject<>));
        return valueObjectInterface?.GenericTypeArguments[0];
    }
}
