using Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Interfaces;

/// <summary>
/// Provides access to the MessageBird SMS API.
/// </summary>
internal interface IMessageBirdIntegrationService
{
    /// <summary>
    /// Creates an SMS message in MessageBird for immediate or scheduled sending.
    /// </summary>
    /// <param name="request">The sender, destination, and content of the message along with any optional settings.</param>
    /// <param name="cancellationToken">Cancels the request or the wait before a retry.</param>
    /// <returns>The final HTTP status, MessageBird response data, and number of retries.</returns>
    /// <exception cref="MessageBirdNotConfiguredException">The access key or the effective originator is missing.</exception>
    Task<MessageBirdSmsResponse> CreateMessageAsync(
        MessageBirdSmsRequest request,
        CancellationToken cancellationToken = default);
}
