using System.Collections.Frozen;
using System.Reflection;
using System.Text.RegularExpressions;
using Domain.Sms.Domain.Templates.Constants;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.Templates.Managers;

/// <inheritdoc cref="ISmsTemplateRanderingManager"/>
internal sealed partial class SmsTemplateRenderingManager : ISmsTemplateRanderingManager
{
    /// <summary>
    /// The case-sensitive keys declared in <see cref="SmsTemplatePlaceholderKeysConstants"/>.
    /// </summary>
    private static readonly FrozenSet<string> SupportedPlaceholderKeySet = typeof(SmsTemplatePlaceholderKeysConstants)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(field => field.IsLiteral && field.FieldType == typeof(string))
        .Select(field => (string)field.GetRawConstantValue()!)
        .ToFrozenSet(StringComparer.Ordinal);

    /// <inheritdoc />
    public void ValidatePlaceholders(string templateText)
    {
        var palceholderList = (IList<Match>)GetPlaceholderRegex().Matches(templateText);
        if (palceholderList.Count is 0)
        {
            return;
        }

        var unknownPlaceholderList = new List<string>(capacity: 0);
        foreach (var placeholder in palceholderList)
        {
            var isContains = SupportedPlaceholderKeySet.Contains(placeholder.Groups["key"].Value);
            if (isContains is false)
            {
                unknownPlaceholderList.Add(placeholder.Value);
            }
        }

        if (unknownPlaceholderList.Count > 0)
        {
            throw new SmsTemplateUnknownPlaceholdersException(unknownPlaceholderList);
        }
    }

    /// <inheritdoc />
    public Task<string> RenderTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDictionary)
    {
        var text = GetPlaceholderRegex().Replace(template.Text, match =>
            placeholderValuesDictionary.TryGetValue(match.Groups["key"].Value, out var value) ? value : match.Value);

        return Task.FromResult(text);
    }

    /// <summary>
    /// Gets the source-generated expression that captures the key inside each placeholder.
    /// </summary>
    [GeneratedRegex(@"\{(?<key>[^{}]+)\}")]
    private static partial Regex GetPlaceholderRegex();
}
