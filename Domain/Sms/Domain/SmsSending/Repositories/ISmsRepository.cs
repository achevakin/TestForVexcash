using Domain.Sms.Domain.SmsSending.Models;

namespace Domain.Sms.Domain.SmsSending.Repositories;

internal interface ISmsRepository
{
    Task AddAsync(SmsModel sms);

    Task SaveAsync(SmsModel sms);

    /// <summary>
    /// Gets the customer's recorded messages with the most recent status changes first.
    /// </summary>
    Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}
