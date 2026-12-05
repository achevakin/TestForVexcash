using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Models;

internal record class SmsTemplate
{
    /// <summary>
    /// Surrogate identifier
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Alias of template
    /// </summary>
    public required SmsTemplateAlias Alias { get; init; }

    /// <summary>
    /// Text with placeholders
    /// </summary>
    public required string Text { get; init; }
}
