using Domain.SharedKernel.ValueObjects.Base;

namespace Domain.SharedKernel.ValueObjects;

/// <summary>
/// Number of credit
/// </summary>
public record class CreditNumber : StringValueObject
{
    public CreditNumber(string value)
        : base(value)
    {
    }

    /// <inheritdoc />
    protected override bool IsValidCore => Value.Length <= 64;
}
