using Domain.Customer.Application.Models.Output;
using Domain.Customer.Application.UseCases.Interfaces;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.SmsSending.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Constants;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;
using System.Globalization;

namespace Domain.Sms.Application.UseCases.Realizations;

internal class SmsSendingUseCaseManager
{
    private readonly ICustomerGettingUseCaseManager _customerGettingUseCaseManager;
    private readonly ISmsTemplateRepository _smsTemplateRepository;
    private readonly ISmsTemplateRanderingManager _smsTemplateRanderingManager;
    private readonly ISmsSendingManager _smsSendingManager;

    public SmsSendingUseCaseManager(
        ICustomerGettingUseCaseManager customerGettingUseCaseManager,
        ISmsTemplateRepository smsTemplateRepository,
        ISmsTemplateRanderingManager smsTemplateRanderingManager,
        ISmsSendingManager smsSendingManager
        )
    {
        _customerGettingUseCaseManager = customerGettingUseCaseManager;
        _smsTemplateRepository = smsTemplateRepository;
        _smsTemplateRanderingManager = smsTemplateRanderingManager;
        _smsSendingManager = smsSendingManager;
    }

    /// <inheritdoc />
    public async Task SendForCreditNumber(CreditNumber creditNumber, SmsTemplateAlias templateAlias)
    {
        // TODO: проверка входных параметров, думаю через экспешнен

        var customerInfo = await _customerGettingUseCaseManager.GetCustomerInfoByCreditNumber(creditNumber);
        var template = await _smsTemplateRepository.GetTemplateByAliasAsync(templateAlias);

        var templateValuesDict = GetPlaceholderValues(customerInfo);
        var text = await _smsTemplateRanderingManager.RenderTemplateAsync(template, templateValuesDict);

        // Вызываем метод отправки сервиса интеграции, он вернет инфу тепизированную и джейсон

        // сохраняем инфу об отправленном сообщении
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
