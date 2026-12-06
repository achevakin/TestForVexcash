using System.Text.Json.Serialization;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Api.Sms.Models;

/// <summary>
/// SMS template details returned by the API.
/// </summary>
public sealed record SmsTemplateResponse
{
    /// <summary>
    /// The template identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The unique template alias.
    /// </summary>
    [JsonPropertyName("alias")]
    public required SmsTemplateAlias Alias { get; init; }

    /// <summary>
    /// The template text with placeholders.
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text { get; init; }
}
