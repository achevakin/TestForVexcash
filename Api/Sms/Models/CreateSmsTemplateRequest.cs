using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Api.Validation;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Api.Sms.Models;

/// <summary>
/// SMS template details supplied to the creation endpoint.
/// </summary>
public sealed record CreateSmsTemplateRequest
{
    /// <summary>
    /// The unique template alias.
    /// </summary>
    [RequiredValueObject<string>]
    [JsonPropertyName("alias")]
    public required SmsTemplateAlias Alias { get; init; }

    /// <summary>
    /// The template text with placeholders.
    /// </summary>
    [Required]
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
