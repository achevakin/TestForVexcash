using Domain.SharedKernel.ValueObjects.Base;

namespace Domain.Sms.Domain.Templates.ValueObjects;

/// <summary>
/// Alias of the sms template
/// </summary>
public record class SmsTemplateAlias : StringValueObject
{
    public SmsTemplateAlias(string value)
        : base(value)
    {

    }

    /// <inheritdoc />
    protected override bool IsValidCore => Value.Length <= 64;
}
