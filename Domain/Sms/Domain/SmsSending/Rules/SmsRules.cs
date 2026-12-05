using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Rules.Interfaces;

namespace Domain.Sms.Domain.SmsSending.Rules;

/// <inheritdoc cref="ISmsRules"/>
internal class SmsRules : ISmsRules
{
    /// <inheritdoc />
    public bool IsSended(SmsModel sms)
    {
        var isSended = sms.Status >= Enums.SmsStatus.Sended;
        return isSended;
    }
}
