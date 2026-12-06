using Domain.Sms.Domain.SmsSending.Models;

namespace Domain.Sms.Application.UseCases.Interfaces;

/// <summary>
/// Reads the SMS history of a customer.
/// </summary>
public interface ISmsHistoryUseCaseManager
{
    /// <summary>
    /// Gets recorded messages by the customer identifier.
    /// </summary>
    /// <param name="customerId">The customer whose SMS history is requested.</param>
    /// <param name="cancellationToken">The token that cancels reading the SMS history.</param>
    Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}
