using System.Text.RegularExpressions;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.Templates.Managers;

/// <inheritdoc cref="ISmsTemplateRanderingManager"/>
internal sealed class SmsTemplateRenderingManager : ISmsTemplateRanderingManager
{
    /// <inheritdoc />
    public Task<string> RenderTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDictionary)
    {
        var text = Regex.Replace(template.Text, @"\{([^{}]+)\}", match =>
            placeholderValuesDictionary.TryGetValue(match.Groups[1].Value, out var value) ? value : match.Value);

        return Task.FromResult(text);
    }
}
