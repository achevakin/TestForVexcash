using Domain.Sms.Domain.SmsSending.Models;

namespace Domain.Sms.Domain.SmsSending.Repositories;

/// <summary>
/// Stores SMS messages and provides their sending history.
/// </summary>
internal interface ISmsRepository
{
    /// <summary>
    /// Records an SMS before submission to a provider.
    /// </summary>
    /// <param name="sms">The message and its initial status.</param>
    Task AddAsync(SmsModel sms);

    /// <summary>
    /// Updates the sending status and provider details of a recorded SMS.
    /// </summary>
    /// <param name="sms">The recorded message with its updated status and provider details.</param>
    Task SaveAsync(SmsModel sms);

    /// <summary>
    /// Gets the customer's recorded messages with the most recent status changes first.
    /// </summary>
    /// <param name="customerId">The customer whose messages to read.</param>
    /// <param name="cancellationToken">The token that cancels the query.</param>
    Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}
