using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.SmsSending.Managers.Interfaces;

/// <summary>
/// Manager for domain logic of sms sending
/// </summary>
internal interface ISmsSendingManager
{
    /// <summary>
    /// Renders the template and sends an SMS.
    /// </summary>
    /// <param name="recipient">The customer and phone number to send the SMS to.</param>
    /// <param name="template">The template to render.</param>
    /// <param name="placeholderValuesDict">The values to substitute for placeholder keys.</param>
    /// <returns>The recorded SMS with the outcome of the sending attempt.</returns>
    Task<SmsModel> SendSmsByTemplateAsync(
        SmsRecipient recipient,
        SmsTemplate template,
        IDictionary<string, string> placeholderValuesDict);
}
