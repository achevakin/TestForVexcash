using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Managers.Interfaces;

/// <summary>
/// Creates SMS templates and replaces their text using the same validation rules.
/// </summary>
internal interface ISmsTemplateManager
{
    /// <summary>
    /// Creates an SMS template with a valid alias and text.
    /// </summary>
    /// <param name="alias">The alias of the new template.</param>
    /// <param name="text">The template text with optional placeholders.</param>
    /// <returns>The validated template.</returns>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    SmsTemplate CreateTemplate(SmsTemplateAlias alias, string text);

    /// <summary>
    /// Replaces the text of the template after validating it.
    /// </summary>
    /// <param name="alias">The alias of the template to update.</param>
    /// <param name="text">The replacement text with optional placeholders.</param>
    /// <param name="cancellationToken">The token that cancels the update.</param>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    Task UpdateTextAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken);
}
