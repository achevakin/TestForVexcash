using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.UseCases.Interfaces;

/// <summary>
/// Sends an SMS to the customer associated with a credit number.
/// </summary>
public interface ISmsSendingUseCaseManager
{
    /// <summary>
    /// Renders the selected template with the customer's details and submits the SMS.
    /// </summary>
    Task<SmsSendingByCreditNumberOutput> SendForCreditNumberAsync(
        CreditNumber creditNumber,
        SmsTemplateAlias templateAlias);
}
