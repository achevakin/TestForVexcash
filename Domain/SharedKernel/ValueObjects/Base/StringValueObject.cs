using Domain.SharedKernel.ValueObjects.Interfaces;

namespace Domain.SharedKernel.ValueObjects.Base;

public abstract record class StringValueObject : IValueObject<string>
{
    /// <inheritdoc />
    public string Value { get; }

    public StringValueObject(string value)
    {
        Value = value;
    }

    /// <inheritdoc />
    public bool IsEmpty => string.IsNullOrWhiteSpace(Value);

    /// <inheritdoc />
    public virtual bool IsValid => IsEmpty || IsValidCore;

    /// <inheritdoc />
    public bool IsValidAndNotEmpty => IsEmpty is false && IsValid;

    /// <summary>
    /// Core method for validity <see cref="Value"/>
    /// </summary>
    protected abstract bool IsValidCore { get; }
}
