namespace Domain.Sms.Application.Exceptions;

/// <summary>
/// The alias is already registered to an SMS template.
/// </summary>
public sealed class SmsTemplateAliasAlreadyExistsException : Exception
{
    /// <summary>
    /// Initializes the exception with the alias conflict message.
    /// </summary>
    public SmsTemplateAliasAlreadyExistsException()
        : base("An SMS template with this alias already exists.")
    {
    }
}
