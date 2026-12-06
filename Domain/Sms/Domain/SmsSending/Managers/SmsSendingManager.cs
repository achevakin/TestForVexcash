using Domain.Sms.Domain.SmsSending.Managers.Interfaces;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Repositories;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Domain.Templates.Managers.Interfaces;
using Domain.Sms.Domain.Templates.Models;

namespace Domain.Sms.Domain.SmsSending.Managers;

/// <inheritdoc cref="ISmsSendingManager"/>
internal class SmsSendingManager : ISmsSendingManager
{
    private readonly ISmsTemplateRanderingManager _smsTemplateRanderingManager;
    private readonly ISmsRepository _smsRepository;
    private readonly ISmsSender _smsSender;

    public SmsSendingManager(
        ISmsTemplateRanderingManager smsTemplateRanderingManager,
        ISmsRepository smsRepository,
        ISmsSender smsSender
        )
    {
        _smsTemplateRanderingManager = smsTemplateRanderingManager;
        _smsRepository = smsRepository;
        _smsSender = smsSender;
    }

    /// <inheritdoc />
    public async Task<SmsModel> SendSmsByTemplateAsync(
        SmsRecipient recipient,
        SmsTemplate template,
        IDictionary<string, string> placeholderValuesDict)
    {
        // TODO: параметры проверить

        var text = await _smsTemplateRanderingManager.RenderTemplateAsync(template, placeholderValuesDict);

        var sms = SmsModel.Create(recipient, template.Id, text, _smsSender.Name);
        await _smsRepository.AddAsync(sms);

        // TODO: обрабобтку токена отмены от реста
        var sendingOutput = await _smsSender.SendAsync(sms);
        if (sendingOutput.IsProviderAccepted is false)
        {
            sms = sms.ChangeToSendingError(
                sendingOutput.ProviderErrorCode,
                sendingOutput.ProviderErrorDescription,
                sendingOutput.ProviderSmsId,
                sendingOutput.ProviderDataJson
            );
            await _smsRepository.SaveAsync(sms);
            return sms;
        }

        sms = sms.ChangeToSended(
            sendingOutput.ProviderSmsId,
            sendingOutput.ProviderDataJson
        );
        await _smsRepository.SaveAsync(sms);
        return sms;
    }
}
