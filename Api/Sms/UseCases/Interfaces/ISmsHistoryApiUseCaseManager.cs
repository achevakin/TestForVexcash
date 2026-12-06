using Api.Sms.Models;
using Domain.SharedKernel.ValueObjects;

namespace Api.Sms.UseCases.Interfaces;

/// <summary>
/// Reads the SMS history associated with a credit number.
/// </summary>
public interface ISmsHistoryApiUseCaseManager
{
    /// <summary>
    /// Resolves the customer by credit number and returns their recorded SMS messages.
    /// </summary>
    /// <exception cref="KeyNotFoundException">No customer has the given credit number.</exception>
    Task<SmsMessageResponse[]> GetByCreditNumberAsync(CreditNumber creditNumber, CancellationToken cancellationToken);
}
