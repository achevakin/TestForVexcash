using Domain.Sms.Domain.SmsSending.Models.Output;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.SmsSending.Managers.Interfaces;

internal interface ISmsSendingManager
{
    Task<SmsSendingOutput> SendSmsByTemplateAsync(SmsTemplate template, IDictionary<string, string> placeholderValuesDict);
}
