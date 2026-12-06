using System.Net;
using System.Text.Json.Nodes;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;

/// <summary>
/// The result of the final attempt to create an SMS message in MessageBird.
/// See <see href="https://developers.messagebird.com/api/sms-messaging/#send-outbound-sms">Send outbound SMS</see>.
/// </summary>
/// <param name="StatusCode">The HTTP status of the final attempt.</param>
/// <param name="VendorData">The deserialized MessageBird response, when available.</param>
/// <param name="RetryCount">The number of requests made after the initial attempt.</param>
/// <param name="ProviderDataJson">The original JSON object, or an empty object when unavailable.</param>
internal sealed record MessageBirdSmsResponse(
    HttpStatusCode StatusCode,
    MessageBirdSmsResponseData? VendorData,
    int RetryCount,
    JsonObject ProviderDataJson)
{
    /// <summary>
    /// Whether the final HTTP status belongs to the 2xx range.
    /// </summary>
    public bool IsSuccessStatusCode => (int)StatusCode is >= 200 and <= 299;
}
