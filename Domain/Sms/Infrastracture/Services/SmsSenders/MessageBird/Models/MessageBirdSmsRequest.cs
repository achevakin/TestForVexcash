using System.Text.Json.Serialization;
using Domain.Sms.Domain.SmsSending.ValueObjects;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;

/// <summary>
/// Parameters for creating an SMS message in MessageBird.
/// See <see href="https://developers.messagebird.com/api/sms-messaging/#send-outbound-sms">Send outbound SMS</see>.
/// </summary>
internal sealed record MessageBirdSmsRequest
{
    /// <summary>
    /// The sender's international phone number or alphanumeric name of up to 11 characters.
    /// If omitted, the integration uses the configured originator.
    /// </summary>
    [JsonPropertyName("originator")]
    public MessageBirdOriginator? Originator { get; init; }

    /// <summary>
    /// The content to send to the recipients.
    /// </summary>
    [JsonPropertyName("body")]
    public required string Body { get; init; }

    /// <summary>
    /// Up to 50 recipient phone numbers in international format. Optional when <see cref="GroupIdList"/> is supplied.
    /// </summary>
    [JsonPropertyName("recipients")]
    public IReadOnlyList<string>? RecipientList { get; init; }

    /// <summary>
    /// The IDs of the MessageBird contact groups that should receive the message.
    /// </summary>
    [JsonPropertyName("groupIds")]
    public IReadOnlyList<string>? GroupIdList { get; init; }

    /// <summary>
    /// The message type. Supported values are <c>sms</c>, <c>binary</c>, and <c>flash</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The caller's reference for the message. Required to receive a status report callback.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// The per-message callback URL that overrides the account's default status report URL.
    /// </summary>
    [JsonPropertyName("reportUrl")]
    public string? ReportUrl { get; init; }

    /// <summary>
    /// The number of seconds during which MessageBird may deliver the message before discarding it.
    /// </summary>
    [JsonPropertyName("validity")]
    public int? Validity { get; init; }

    /// <summary>
    /// The identifier of the SMS route to use.
    /// </summary>
    [JsonPropertyName("gateway")]
    public int? Gateway { get; init; }

    /// <summary>
    /// Additional data for a binary message, such as its user data header (<c>udh</c>).
    /// </summary>
    [JsonPropertyName("typeDetails")]
    public IReadOnlyDictionary<string, string>? TypeDetailDict { get; init; }

    /// <summary>
    /// The requested SMS encoding. Use <c>plain</c> for GSM 03.38, <c>unicode</c> for Unicode, or <c>auto</c> for automatic selection.
    /// </summary>
    [JsonPropertyName("datacoding")]
    public string? DataCoding { get; init; }

    /// <summary>
    /// The SMS message class from 0 through 3. Class 0 is flash and class 1 is normal.
    /// </summary>
    [JsonPropertyName("mclass")]
    public int? MessageClass { get; init; }

    /// <summary>
    /// Whether to shorten all URLs in the message body using the MessageBird beta feature.
    /// </summary>
    [JsonPropertyName("shortenUrls")]
    public bool? ShortenUrls { get; init; }

    /// <summary>
    /// The desired send time. Leave empty for immediate sending.
    /// </summary>
    [JsonPropertyName("scheduledDatetime")]
    public DateTimeOffset? ScheduledDatetime { get; init; }

    /// <summary>
    /// The message creation timestamp supplied to MessageBird.
    /// </summary>
    [JsonPropertyName("createdDatetime")]
    public DateTimeOffset? CreatedDatetime { get; init; }

    /// <summary>
    /// The SMS short code included in the outbound request.
    /// </summary>
    [JsonPropertyName("shortcode")]
    public int? Shortcode { get; init; }
}
