using Api.Customer.Models;
using Api.Customer.UseCases.Interfaces;
using Domain.Customer.Application.Models.Input;
using Domain.Customer.Application.Models.Output;
using Domain.Customer.Application.UseCases.Interfaces;

namespace Api.Customer.UseCases;

/// <summary>
/// Maps customer HTTP contracts to the customer application use cases.
/// </summary>
public sealed class CustomerApiUseCaseManager : ICustomerApiUseCaseManager
{
    private readonly ICustomerUseCaseManager _customerUseCaseManager;

    /// <summary>
    /// Initializes the API use case manager with the customer use cases.
    /// </summary>
    /// <param name="customerUseCaseManager">The customer application use cases.</param>
    public CustomerApiUseCaseManager(ICustomerUseCaseManager customerUseCaseManager)
    {
        _customerUseCaseManager = customerUseCaseManager;
    }

    /// <inheritdoc />
    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var input = new CustomerCreationInput(
            request.Name,
            request.Phone,
            request.CreditNumber,
            request.Amount,
            request.DueDate);

        var customer = await _customerUseCaseManager.CreateAsync(input, cancellationToken);
        return ToResponse(customer);
    }

    /// <inheritdoc />
    public async Task<CustomerListResponse> GetAllAsync(CancellationToken cancellationToken)
    {
        var customerList = await _customerUseCaseManager.GetAllAsync(cancellationToken);
        return new CustomerListResponse
        {
            CustomerList = customerList.Select(ToResponse).ToList(),
        };
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return _customerUseCaseManager.DeleteAsync(id, cancellationToken);
    }

    /// <summary>
    /// Maps an application result to the HTTP response model.
    /// </summary>
    /// <param name="customer">The customer to map.</param>
    /// <returns>The customer response.</returns>
    private static CustomerResponse ToResponse(CustomerInfoOutput customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            CreditNumber = customer.CreditNumber,
            Amount = customer.Amount,
            DueDate = customer.DueDate,
        };
    }
}
