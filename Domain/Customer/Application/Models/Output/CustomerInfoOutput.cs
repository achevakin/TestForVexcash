using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Application.Models.Output;

/// <summary>
/// Information about customer
/// </summary>
public record struct CustomerInfoOutput
{
    /// <summary>
    /// The customer identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Name of customer
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Phone of customer
    /// </summary>
    public required PhoneNumber Phone { get; init; }

    /// <summary>
    /// Number of credit
    /// </summary>
    public required CreditNumber CreditNumber { get; init; }

    /// <summary>
    /// Amount of credit
    /// </summary>
    public required decimal Amount { get; init; }

    /// <summary>
    /// The credit due date.
    /// </summary>
    public required DateOnly DueDate { get; init; }
}
