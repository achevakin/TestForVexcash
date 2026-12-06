using System.Globalization;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Models.Output;
using Domain.Sms.Domain.SmsSending.Services;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Interfaces;
using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird;

/// <summary>
/// Sends domain SMS messages through MessageBird and maps the provider response to the domain result.
/// </summary>
internal class MessageBirdSmsSender : ISmsSender
{
    private const string DefaultDataCoding = "auto";

    private readonly IMessageBirdIntegrationService _messageBirdIntegrationService;
    private const string _originator = "";

    /// <summary>
    /// Initializes the SMS sender with the MessageBird integration service.
    /// </summary>
    /// <param name="messageBirdIntegrationService">The service that creates SMS messages in MessageBird.</param>
    public MessageBirdSmsSender(
        IMessageBirdIntegrationService messageBirdIntegrationService
        )
    {
        _messageBirdIntegrationService = messageBirdIntegrationService;
    }

    /// <summary>
    /// The SMS provider name stored with the sending result.
    /// </summary>
    public string Name => "MessageBird";

    /// <summary>
    /// Requests that MessageBird send the SMS to its recipient and maps the provider's acceptance or error to the domain result.
    /// </summary>
    /// <param name="sms">The SMS message and recipient to send it to.</param>
    /// <returns>The provider acceptance flag, message ID, and any available error details.</returns>
    public async Task<SmsSendingOutput> SendAsync(SmsModel sms)
    {
        var response = await _messageBirdIntegrationService.CreateMessageAsync(new MessageBirdSmsRequest
        {
            Originator = _originator,
            Body = sms.Text,
            RecipientList = [sms.Recipient.Phone],
            Reference = sms.Id.ToString(),
            DataCoding = DefaultDataCoding,
        });

        var errorList = response.VendorData?.ErrorList;
        if (response.IsSuccessStatusCode && errorList is not { Count: > 0 })
        {
            return new SmsSendingOutput
            {
                IsProviderAccepted = true,
                ProviderSmsId = response.VendorData?.Id,
                ProviderErrorCode = null,
                ProviderErrorDescription = null,
                ProviderDataJson = response.ProviderDataJson,
            };
        }

        var error = errorList?.FirstOrDefault();
        return new SmsSendingOutput
        {
            IsProviderAccepted = false,
            ProviderSmsId = response.VendorData?.Id,
            ProviderErrorCode = error?.Code?.ToString(CultureInfo.InvariantCulture),
            ProviderErrorDescription = error?.Description,
            ProviderDataJson = response.ProviderDataJson,
        };
    }
}
