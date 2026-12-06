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
    /// <param name="creditNumber">The credit number associated with the customer.</param>
    /// <param name="cancellationToken">The token that cancels reading the SMS history.</param>
    /// <exception cref="KeyNotFoundException">No customer has the given credit number.</exception>
    Task<SmsMessageResponse[]> GetByCreditNumberAsync(CreditNumber creditNumber, CancellationToken cancellationToken);
}
