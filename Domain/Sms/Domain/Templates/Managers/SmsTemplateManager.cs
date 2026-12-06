using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Managers;

/// <inheritdoc cref="ISmsTemplateManager"/>
/// <param name="smsTemplateRenderingManager">The manager that checks placeholder keys.</param>
/// <param name="smsTemplateRepository">The repository used to save replacement text.</param>
internal sealed class SmsTemplateManager(
    ISmsTemplateRanderingManager smsTemplateRenderingManager,
    ISmsTemplateRepository smsTemplateRepository) : ISmsTemplateManager
{
    /// <inheritdoc />
    public SmsTemplate CreateTemplate(SmsTemplateAlias alias, string text)
    {
        if (!alias.IsValidAndNotEmpty)
        {
            throw new ArgumentException("A valid template alias is required.", nameof(alias));
        }

        ValidateText(text);

        return new SmsTemplate
        {
            Id = Guid.CreateVersion7(),
            Alias = alias,
            Text = text,
        };
    }

    /// <inheritdoc />
    public Task UpdateTextAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken)
    {
        ValidateText(text);
        return smsTemplateRepository.UpdateAsync(alias, text, cancellationToken);
    }

    /// <summary>
    /// Checks that the template has text and uses supported placeholders.
    /// </summary>
    /// <param name="text">The template text to validate.</param>
    private void ValidateText(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        smsTemplateRenderingManager.ValidatePlaceholders(text);
    }
}
