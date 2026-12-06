using Domain.Customer.Application.Models.Output;
using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Application.UseCases.Interfaces;

/// <summary>
/// Use case manager for getting information about customer
/// </summary>
internal interface ICustomerGettingUseCaseManager
{
    /// <summary>
    /// Get customer information by number of credit
    /// </summary>
    /// <param name="creditNumber">The credit number to look up.</param>
    /// <returns>The customer associated with the credit number.</returns>
    /// <exception cref="KeyNotFoundException">There is no customer with the given credit number.</exception>
    Task<CustomerInfoOutput> GetCustomerInfoByCreditNumber(CreditNumber creditNumber);
}
