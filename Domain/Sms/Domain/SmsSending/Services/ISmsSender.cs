using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Models.Output;

namespace Domain.Sms.Domain.SmsSending.Services;

internal interface ISmsSender
{
    string Name { get; }

    Task<SmsSendingOutput> SendAsync(SmsModel sms);
}
