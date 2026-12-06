using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Application.Models.Input;

/// <summary>
/// Input for creating a customer.
/// </summary>
/// <param name="Name">The customer's name.</param>
/// <param name="Phone">The customer's phone number.</param>
/// <param name="CreditNumber">The customer's credit number.</param>
/// <param name="Amount">The credit amount.</param>
/// <param name="DueDate">The credit due date.</param>
public sealed record CustomerCreationInput(
    string Name,
    PhoneNumber Phone,
    CreditNumber CreditNumber,
    decimal Amount,
    DateOnly DueDate);
