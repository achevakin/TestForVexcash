using System.Text.Json.Nodes;

namespace Domain.Sms.Domain.SmsSending.Models.Output;

internal record struct SmsSendingOutput
{
    /// <summary>
    /// Flag, that provider accepted request succefully
    /// </summary>
    public required bool IsProviderAccepted { get; init; }

    /// <summary>
    /// ID of SMS in provider system
    /// </summary>
    public required string? ProviderSmsId { get; init; }

    /// <summary>
    /// Error code from provider system if <see cref="IsProviderAccepted"/> = <see langword="false"/>
    /// </summary>
    public required string? ProviderErrorCode { get; init; }

    /// <summary>
    /// Error description from provider system if <see cref="IsProviderAccepted"/> = <see langword="false"/>
    /// </summary>
    public required string? ProviderErrorDescription { get; init; }

    /// <summary>
    /// Data returned by the provider, when available.
    /// </summary>
    public required JsonObject? ProviderDataJson { get; init; }
}
