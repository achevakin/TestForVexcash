using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Repositories;

namespace Domain.Sms.Application.UseCases.Realizations;

/// <inheritdoc cref="ISmsHistoryUseCaseManager"/>
internal sealed class SmsHistoryUseCaseManager(ISmsRepository smsRepository) : ISmsHistoryUseCaseManager
{
    /// <inheritdoc />
    public Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
    {
        return smsRepository.GetByCustomerIdAsync(customerId, cancellationToken);
    }
}
