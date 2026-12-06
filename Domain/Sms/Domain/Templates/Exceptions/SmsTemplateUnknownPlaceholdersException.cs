namespace Domain.Sms.Domain.Templates.Exceptions;

/// <summary>
/// The SMS template text contains unsupported placeholders.
/// </summary>
public sealed class SmsTemplateUnknownPlaceholdersException : ArgumentException
{
    /// <summary>
    /// Initializes the error with the unsupported placeholders found in the text.
    /// </summary>
    /// <param name="unknownPlaceholderList">The distinct unsupported placeholders, including their braces.</param>
    public SmsTemplateUnknownPlaceholdersException(IReadOnlyList<string> unknownPlaceholderList)
        : base($"Unsupported SMS template placeholders: {string.Join(", ", unknownPlaceholderList)}.")
    {
    }
}
