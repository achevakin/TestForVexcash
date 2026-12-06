namespace Domain.Customer.Application.Exceptions;

/// <summary>
/// The credit number is already registered to a customer.
/// </summary>
public sealed class CustomerCreditNumberAlreadyExistsException : Exception
{
    /// <summary>
    /// Initializes the exception with the credit number conflict message.
    /// </summary>
    public CustomerCreditNumberAlreadyExistsException()
        : base("A customer with this credit number already exists.")
    {
    }
}
