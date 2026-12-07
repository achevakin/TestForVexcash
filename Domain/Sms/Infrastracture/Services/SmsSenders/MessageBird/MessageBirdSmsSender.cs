using System.Globalization;
using Domain.DynamicSettings.Application.Exceptions;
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

    /// <summary>
    /// Initializes the SMS sender with the MessageBird integration service.
    /// </summary>
    /// <param name="messageBirdIntegrationService">The service that creates SMS messages in MessageBird.</param>
    public MessageBirdSmsSender(IMessageBirdIntegrationService messageBirdIntegrationService)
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
        MessageBirdSmsResponse response;
        try
        {
            response = await _messageBirdIntegrationService.CreateMessageAsync(new MessageBirdSmsRequest
            {
                Body = sms.Text,
                RecipientList = [sms.Recipient.Phone.Value],
                Reference = sms.Id.ToString(),
                DataCoding = DefaultDataCoding,
            });
        }
        catch (MessageBirdNotConfiguredException exception)
        {
            return Failure("messagebird_not_configured", exception.Message);
        }
        catch (DynamicSettingsBusyException exception)
        {
            return Failure("messagebird_settings_busy", exception.Message);
        }
        catch (ArgumentException exception)
        {
            return Failure("messagebird_invalid_request", exception.Message);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException or OperationCanceledException)
        {
            return Failure("messagebird_transport_error", "Could not confirm SMS acceptance by MessageBird.");
        }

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
            ProviderErrorCode = error?.Code?.ToString(CultureInfo.InvariantCulture)
                ?? ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture),
            ProviderErrorDescription = error?.Description,
            ProviderDataJson = response.ProviderDataJson,
        };
    }

    /// <summary>
    /// Builds a failed sending result when the attempt yields no provider response.
    /// </summary>
    /// <param name="errorCode">The application error code for this failure.</param>
    /// <param name="description">The description of the failure.</param>
    private static SmsSendingOutput Failure(string errorCode, string description)
    {
        return new SmsSendingOutput
        {
            IsProviderAccepted = false,
            ProviderSmsId = null,
            ProviderErrorCode = errorCode,
            ProviderErrorDescription = description,
            ProviderDataJson = null,
        };
    }
}
