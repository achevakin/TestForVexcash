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
    /// Send sms by template
    /// </summary>
    /// <param name="template">templtae for sms</param>
    /// <param name="placeholderValuesDict">parameters for substitute in template</param>
    /// <returns>Model of SMS even if bad sending</returns>
    Task<SmsModel> SendSmsByTemplateAsync(
        SmsRecipient recipient,
        SmsTemplate template,
        IDictionary<string, string> placeholderValuesDict);
}
