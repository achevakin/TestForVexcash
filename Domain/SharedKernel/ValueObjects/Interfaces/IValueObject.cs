namespace Domain.SharedKernel.ValueObjects.Interfaces;

internal interface IValueObject<T>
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
