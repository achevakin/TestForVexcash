using Domain.Sms.Domain.SmsSending.Models;

namespace Domain.Sms.Domain.SmsSending.Repositories;

internal interface ISmsRepository
{
    Task AddAsync(SmsModel sms);

    Task SaveAsync(SmsModel sms);
}
