using System.Text.Json.Serialization;
using Api.Validation;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Api.Sms.Models;

/// <summary>
/// Identifies the credit and template for an SMS.
/// </summary>
public sealed record SendSmsRequest
{
    /// <summary>
    /// The customer's credit number.
    /// </summary>
    [RequiredValueObject<string>]
    [JsonPropertyName("creditNumber")]
    public required CreditNumber CreditNumber { get; init; }

    /// <summary>
    /// The alias of the template to render.
    /// </summary>
    [RequiredValueObject<string>]
    [JsonPropertyName("templateAlias")]
    public required SmsTemplateAlias TemplateAlias { get; init; }
}
