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
    /// <param name="creditNumber">number of credit</param>
    Task<CustomerInfoOutput> GetCustomerInfoByCreditNumber(CreditNumber creditNumber);
}
