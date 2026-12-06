namespace Domain.Sms.Domain.Templates.Exceptions;

/// <summary>
/// No SMS template exists with the requested alias.
/// </summary>
public sealed class SmsTemplateNotFoundException : KeyNotFoundException
{
    /// <summary>
    /// Initializes the exception with the missing template message.
    /// </summary>
    public SmsTemplateNotFoundException()
        : base("SMS template with the given alias was not found.")
    {
    }
}
