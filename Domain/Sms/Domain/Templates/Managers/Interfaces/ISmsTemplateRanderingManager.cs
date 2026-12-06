using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.Templates.Managers.Interfaces;

/// <summary>
/// Manager for template rendering
/// </summary>
internal interface ISmsTemplateRanderingManager
{
    /// <summary>
    /// Checks that every placeholder in the template text has a supported key.
    /// </summary>
    /// <param name="templateText">The SMS template text to validate.</param>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    void ValidatePlaceholders(string templateText);

    /// <summary>
    /// Render the template
    /// </summary>
    /// <param name="template">Template for rendering</param>
    /// <param name="placeholderValuesDictionary">value for substitute</param>
    Task<string> RenderTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDictionary);
}
