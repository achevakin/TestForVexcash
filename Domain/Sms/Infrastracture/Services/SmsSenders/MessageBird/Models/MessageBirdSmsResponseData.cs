using System.Text.Json.Serialization;

namespace Domain.Sms.Infrastracture.Services.SmsSenders.MessageBird.Models;

/// <summary>
/// The message or error details returned by the MessageBird SMS API.
/// See <see href="https://developers.messagebird.com/api/sms-messaging/#the-message-object">The message object</see>
/// and <see href="https://developers.messagebird.com/api/#api-errors">API errors</see>.
/// </summary>
internal sealed record MessageBirdSmsResponseData
{
    /// <summary>
    /// The unique message identifier assigned by MessageBird.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The API URL for retrieving the message.
    /// </summary>
    [JsonPropertyName("href")]
    public string? Href { get; init; }

    /// <summary>
    /// The message direction. <c>mt</c> is outbound and <c>mo</c> is inbound.
    /// </summary>
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// The reported message type, such as <c>sms</c>, <c>binary</c>, or <c>flash</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The phone number or alphanumeric name of the sender.
    /// </summary>
    [JsonPropertyName("originator")]
    public string? Originator { get; init; }

    /// <summary>
    /// The message content returned by MessageBird.
    /// </summary>
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    /// <summary>
    /// The caller-supplied reference used to correlate the message and its status reports.
    /// </summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>
    /// The status report callback URL associated with this message, when available.
    /// </summary>
    [JsonPropertyName("reportUrl")]
    public string? ReportUrl { get; init; }

    /// <summary>
    /// The validity period reported by MessageBird, in seconds.
    /// </summary>
    [JsonPropertyName("validity")]
    public int? Validity { get; init; }

    /// <summary>
    /// The identifier of the SMS route reported by MessageBird.
    /// </summary>
    [JsonPropertyName("gateway")]
    public int? Gateway { get; init; }

    /// <summary>
    /// Additional message data, such as the user data header (<c>udh</c>) for a binary message.
    /// </summary>
    [JsonPropertyName("typeDetails")]
    public IReadOnlyDictionary<string, string>? TypeDetailDict { get; init; }

    /// <summary>
    /// The SMS encoding reported by MessageBird.
    /// </summary>
    [JsonPropertyName("datacoding")]
    public string? DataCoding { get; init; }

    /// <summary>
    /// The reported SMS message class. Class 0 is flash and class 1 is normal.
    /// </summary>
    [JsonPropertyName("mclass")]
    public int? MessageClass { get; init; }

    /// <summary>
    /// The scheduled send time, when the message is scheduled.
    /// </summary>
    [JsonPropertyName("scheduledDatetime")]
    public DateTimeOffset? ScheduledDatetime { get; init; }

    /// <summary>
    /// The time the message was created in MessageBird.
    /// </summary>
    [JsonPropertyName("createdDatetime")]
    public DateTimeOffset? CreatedDatetime { get; init; }

    /// <summary>
    /// Aggregate delivery counts and details for individual recipients.
    /// </summary>
    [JsonPropertyName("recipients")]
    public MessageBirdSmsRecipients? Recipients { get; init; }

    /// <summary>
    /// The errors reported by MessageBird when the API request fails.
    /// </summary>
    [JsonPropertyName("errors")]
    public IReadOnlyList<MessageBirdSmsError>? ErrorList { get; init; }
}

/// <summary>
/// Delivery counts and per-recipient results for an SMS message.
/// See <see href="https://developers.messagebird.com/api/sms-messaging/#the-recipients-array">The recipients array</see>.
/// </summary>
internal sealed record MessageBirdSmsRecipients
{
    /// <summary>
    /// The total number of recipients for the message.
    /// </summary>
    [JsonPropertyName("totalCount")]
    public int? TotalCount { get; init; }

    /// <summary>
    /// The number of recipients whose messages are sent or buffered and still awaiting delivery confirmation.
    /// </summary>
    [JsonPropertyName("totalSentCount")]
    public int? TotalSentCount { get; init; }

    /// <summary>
    /// The number of recipients with confirmed delivery.
    /// </summary>
    [JsonPropertyName("totalDeliveredCount")]
    public int? TotalDeliveredCount { get; init; }

    /// <summary>
    /// The number of recipients for whom delivery failed.
    /// </summary>
    [JsonPropertyName("totalDeliveryFailedCount")]
    public int? TotalDeliveryFailedCount { get; init; }

    /// <summary>
    /// The delivery details for the individual recipients.
    /// </summary>
    [JsonPropertyName("items")]
    public IReadOnlyList<MessageBirdSmsRecipient>? ItemList { get; init; }
}

/// <summary>
/// Delivery details for a single SMS recipient.
/// See <see href="https://developers.messagebird.com/api/sms-messaging/#the-items-array">The items array</see>.
/// </summary>
internal sealed record MessageBirdSmsRecipient
{
    /// <summary>
    /// The recipient's international mobile phone number (MSISDN).
    /// </summary>
    [JsonPropertyName("recipient")]
    public long? Recipient { get; init; }

    /// <summary>
    /// The latest delivery status for this recipient, such as <c>sent</c>, <c>delivered</c>, or <c>delivery_failed</c>.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The reason given by MessageBird for the latest delivery status.
    /// </summary>
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// An optional error code that gives more detail about a delivery failure.
    /// </summary>
    [JsonPropertyName("statusErrorCode")]
    public int? StatusErrorCode { get; init; }

    /// <summary>
    /// The timestamp of the latest delivery status.
    /// </summary>
    [JsonPropertyName("statusDatetime")]
    public DateTimeOffset? StatusDatetime { get; init; }

    /// <summary>
    /// The country associated with the recipient's mobile phone number.
    /// </summary>
    [JsonPropertyName("recipientCountry")]
    public string? RecipientCountry { get; init; }

    /// <summary>
    /// The international dialing code associated with the recipient's number.
    /// </summary>
    [JsonPropertyName("recipientCountryPrefix")]
    public int? RecipientCountryPrefix { get; init; }

    /// <summary>
    /// The name of the recipient's mobile operator.
    /// </summary>
    [JsonPropertyName("recipientOperator")]
    public string? RecipientOperator { get; init; }

    /// <summary>
    /// The combined mobile country and network code reported for the message.
    /// </summary>
    [JsonPropertyName("mccmnc")]
    public string? Mccmnc { get; init; }

    /// <summary>
    /// The mobile country code portion of <see cref="Mccmnc"/>.
    /// </summary>
    [JsonPropertyName("mcc")]
    public string? Mcc { get; init; }

    /// <summary>
    /// The mobile network code portion of <see cref="Mccmnc"/>.
    /// </summary>
    [JsonPropertyName("mnc")]
    public string? Mnc { get; init; }

    /// <summary>
    /// The message length in characters for the encoding used.
    /// </summary>
    [JsonPropertyName("messageLength")]
    public int? MessageLength { get; init; }

    /// <summary>
    /// The number of SMS segments reported by MessageBird.
    /// </summary>
    [JsonPropertyName("messagePartCount")]
    public int? MessagePartCount { get; init; }

    /// <summary>
    /// The price data reported for this recipient.
    /// </summary>
    [JsonPropertyName("price")]
    public MessageBirdSmsPrice? Price { get; init; }
}

/// <summary>
/// Billing information for an SMS message sent to a recipient.
/// See the price fields in <see href="https://developers.messagebird.com/api/sms-messaging/#the-items-array">The items array</see>.
/// </summary>
/// <param name="Amount">The billed amount, when available.</param>
/// <param name="Currency">The alphabetic currency code for the billed amount, when available.</param>
internal sealed record MessageBirdSmsPrice(
    [property: JsonPropertyName("amount")] decimal? Amount,
    [property: JsonPropertyName("currency")] string? Currency);

/// <summary>
/// An individual error reported by the MessageBird API.
/// See <see href="https://developers.messagebird.com/api/#api-errors">API errors</see>.
/// </summary>
/// <param name="Code">The numeric error code assigned by MessageBird.</param>
/// <param name="Description">The human-readable explanation of the error.</param>
/// <param name="Parameter">The affected request parameter, when the error is parameter specific.</param>
internal sealed record MessageBirdSmsError(
    [property: JsonPropertyName("code")] int? Code,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("parameter")] string? Parameter);
