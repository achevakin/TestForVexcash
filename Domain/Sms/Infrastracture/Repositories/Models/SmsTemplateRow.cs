using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Infrastracture.Repositories.Models;

/// <summary>
/// Represents a row in the SMS template table.
/// </summary>
internal sealed record SmsTemplateRow
{
    /// <summary>
    /// The template identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// The template alias.
    /// </summary>
    public required SmsTemplateAlias Alias { get; init; }

    /// <summary>
    /// The template text with placeholders.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// Maps a template to a database row.
    /// </summary>
    public static SmsTemplateRow FromDomain(SmsTemplate template)
    {
        return new SmsTemplateRow
        {
            Id = template.Id,
            Alias = template.Alias,
            Text = template.Text,
        };
    }

    /// <summary>
    /// Reconstructs a template from the database row.
    /// </summary>
    public SmsTemplate ToDomain()
    {
        return new SmsTemplate
        {
            Id = Id,
            Alias = Alias,
            Text = Text,
        };
    }
}
