using System.Text.Json.Serialization;

namespace Api.Customer.Models;

/// <summary>
/// Response containing the list of customers.
/// </summary>
public sealed record CustomerListResponse
{
    /// <summary>
    /// The customers returned by the API.
    /// </summary>
    [JsonPropertyName("customerList")]
    public required IReadOnlyList<CustomerResponse> CustomerList { get; init; }
}
