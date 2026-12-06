using Domain.Customer.Application.Models.Output;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Application.UseCases.Interfaces;
using Domain.Sms.Domain.SmsSending.Managers.Interfaces;
using Domain.Sms.Domain.SmsSending.Rules.Interfaces;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Domain.Templates.Constants;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;
using System.Globalization;

namespace Domain.Sms.Application.UseCases.Realizations;

/// <inheritdoc cref="ISmsSendingUseCaseManager"/>
internal class SmsSendingUseCaseManager : ISmsSendingUseCaseManager
{
    private readonly ICustomerGettingUseCaseManager _customerGettingUseCaseManager;
    private readonly ISmsTemplateRepository _smsTemplateRepository;
    private readonly ISmsSendingManager _smsSendingManager;
    private readonly ISmsRules _smsRules;

    public SmsSendingUseCaseManager(
        ICustomerGettingUseCaseManager customerGettingUseCaseManager,
        ISmsTemplateRepository smsTemplateRepository,
        ISmsSendingManager smsSendingManager,
        ISmsRules smsRules
        )
    {
        _customerGettingUseCaseManager = customerGettingUseCaseManager;
        _smsTemplateRepository = smsTemplateRepository;
        _smsSendingManager = smsSendingManager;
        _smsRules = smsRules;
    }

    /// <inheritdoc />
    public async Task<SmsSendingByCreditNumberOutput> SendForCreditNumberAsync(
        CreditNumber creditNumber,
        SmsTemplateAlias templateAlias)
    {
        // TODO: проверка входных параметров, думаю через экспешнен

        var customerInfo = await _customerGettingUseCaseManager.GetCustomerInfoByCreditNumber(creditNumber);
        var template = await _smsTemplateRepository.GetByAliasAsync(templateAlias, CancellationToken.None);
        var templateValuesDict = GetPlaceholderValues(customerInfo);
        var recipient = new SmsRecipient
        {
            Id = customerInfo.Id,
            Phone = customerInfo.Phone,
        };
        var sms = await _smsSendingManager.SendSmsByTemplateAsync(recipient, template, templateValuesDict);

        var isSended = _smsRules.IsSended(sms);
        if (isSended is false)
        {
            return new SmsSendingByCreditNumberOutput
            {
                IsSended = false,
                Id = sms.Id,
            };
        }

        return new SmsSendingByCreditNumberOutput
        {
            IsSended = true,
            Id = sms.Id,
        };
    }

    /// <summary>
    /// Get placeholders values for template
    /// </summary>
    /// <param name="customer">customer data</param>
    private IDictionary<string, string> GetPlaceholderValues(CustomerInfoOutput customer)
    {
        var dict = new Dictionary<string, string>
        {
            [SmsTemplatePlaceholderKeysConstants.CreditNumber] = customer.CreditNumber.Value,
            [SmsTemplatePlaceholderKeysConstants.CustomerName] = customer.Name,
            [SmsTemplatePlaceholderKeysConstants.CreditAmount] = customer.Amount.ToString(CultureInfo.InvariantCulture),
            [SmsTemplatePlaceholderKeysConstants.CreditDueDate] = customer.DueDate.ToString("dd.MM.yyyy"),// TODO: в дин. настройки
        };

        return dict;
    }
}
