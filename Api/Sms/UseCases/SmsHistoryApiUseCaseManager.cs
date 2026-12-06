using Api.Sms.Models;
using Api.Sms.UseCases.Interfaces;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Application.UseCases.Interfaces;

namespace Api.Sms.UseCases;

/// <inheritdoc cref="ISmsHistoryApiUseCaseManager"/>
/// <param name="customerGettingUseCaseManager">The use case that resolves the customer by credit number.</param>
/// <param name="smsHistoryUseCaseManager">The use case that reads messages by customer identifier.</param>
internal sealed class SmsHistoryApiUseCaseManager(
    ICustomerGettingUseCaseManager customerGettingUseCaseManager,
    ISmsHistoryUseCaseManager smsHistoryUseCaseManager) : ISmsHistoryApiUseCaseManager
{
    /// <inheritdoc />
    public async Task<SmsMessageResponse[]> GetByCreditNumberAsync(
        CreditNumber creditNumber,
        CancellationToken cancellationToken)
    {
        var customer = await customerGettingUseCaseManager.GetCustomerInfoByCreditNumber(creditNumber);
        var messageList = await smsHistoryUseCaseManager.GetByCustomerIdAsync(customer.Id, cancellationToken);
        return Array.ConvertAll(messageList, message => new SmsMessageResponse(
            message.Id,
            message.TemplateId,
            message.Recipient.Phone,
            message.Text,
            message.Status,
            message.StatusChangedDateUtc));
    }
}
