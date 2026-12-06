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
    Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
}
