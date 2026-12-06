using System.ComponentModel.DataAnnotations;
using Domain.SharedKernel.ValueObjects.Interfaces;

namespace Api.Validation;

/// <summary>
/// Requires a value object with a non-empty underlying value.
/// </summary>
/// <typeparam name="TValue">The underlying value type.</typeparam>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
internal sealed class RequiredValueObjectAttribute<TValue> : RequiredAttribute
{
    /// <inheritdoc />
    public override bool IsValid(object? value)
    {
        return value is IValueObject<TValue> { IsEmpty: false };
    }
}
