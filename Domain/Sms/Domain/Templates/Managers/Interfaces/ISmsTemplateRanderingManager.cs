using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.Templates.Managers.Interfaces;

/// <summary>
/// Manager for template rendering
/// </summary>
internal interface ISmsTemplateRanderingManager
{
    /// <summary>
    /// Render the template
    /// </summary>
    /// <param name="template">Template for rendering</param>
    /// <param name="placeholderValuesDictionary">value for substitute</param>
    Task<string> RenderTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDictionary);
}
