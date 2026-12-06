namespace Domain.SharedKernel.ValueObjects.Interfaces;

/// <summary>
/// Represents a value with domain validation rules.
/// </summary>
/// <typeparam name="T">The type of the underlying value.</typeparam>
public interface IValueObject<T>
{
    /// <summary>
    /// Value
    /// </summary>
    T Value { get; }

    /// <summary>
    /// Return <see langword="true"/> if <see cref="Value"/> not empty
    /// </summary>
    bool IsEmpty { get; }

    /// <summary>
    /// Return <see langword="true"/> if <see cref="Value"/> is correct value or empty
    /// </summary>
    bool IsValid { get; }

    /// <summary>
    /// Return <see langword="true"/> if <see cref="Value"/> is not empty and correct
    /// </summary>
    bool IsValidAndNotEmpty { get; }
}
