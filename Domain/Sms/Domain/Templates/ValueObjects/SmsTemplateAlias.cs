using System.Diagnostics.CodeAnalysis;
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

    /// <summary>
    /// Parses a non-empty template alias from text.
    /// </summary>
    /// <param name="value">The alias to parse.</param>
    /// <param name="alias">The parsed alias when valid.</param>
    /// <returns><see langword="true"/> if the alias is valid and non-empty.</returns>
    public static bool TryParse(string? value, [NotNullWhen(true)] out SmsTemplateAlias? alias)
    {
        alias = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var parsedAlias = new SmsTemplateAlias(value);
        if (!parsedAlias.IsValid)
        {
            return false;
        }

        alias = parsedAlias;
        return true;
    }

    /// <inheritdoc />
    protected override bool IsValidCore => Value.Length <= 64;
}
