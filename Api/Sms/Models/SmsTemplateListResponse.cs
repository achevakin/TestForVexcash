using System.Text.Json.Serialization;

namespace Api.Sms.Models;

/// <summary>
/// Response containing the list of SMS templates.
/// </summary>
public sealed record SmsTemplateListResponse
{
    /// <summary>
    /// The templates returned by the API.
    /// </summary>
    [JsonPropertyName("smsTemplateList")]
    public required IReadOnlyList<SmsTemplateResponse> SmsTemplateList { get; init; }
}
