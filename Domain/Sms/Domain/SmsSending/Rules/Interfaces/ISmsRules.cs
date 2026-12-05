using Domain.Sms.Domain.SmsSending.Models;

namespace Domain.Sms.Domain.SmsSending.Rules.Interfaces;

internal interface ISmsRules
{
    bool IsSended(SmsModel sms);
}
