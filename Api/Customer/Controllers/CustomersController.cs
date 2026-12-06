using Api.Customer.Models;
using Api.Customer.UseCases.Interfaces;
using Domain.Customer.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Customer.Controllers;

/// <summary>
/// Exposes HTTP endpoints for managing customers.
/// </summary>
[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private const string CustomerByIdRoute = "CustomerById";

    private readonly ICustomerApiUseCaseManager _customerUseCaseManager;

    /// <summary>
    /// Initializes the controller with the customer API use cases.
    /// </summary>
    /// <param name="customerUseCaseManager">The API use case manager.</param>
    public CustomersController(ICustomerApiUseCaseManager customerUseCaseManager)
    {
        _customerUseCaseManager = customerUseCaseManager;
    }

    /// <summary>
    /// Creates a customer.
    /// </summary>
    /// <param name="request">The details of the new customer.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The created customer or an error response.</returns>
    [HttpPost]
    [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CustomerResponse>> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _customerUseCaseManager.CreateAsync(request, cancellationToken);
            return CreatedAtRoute(CustomerByIdRoute, new { id = customer.Id }, customer);
        }
        catch (CustomerCreditNumberAlreadyExistsException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>
    /// Gets all customers.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The response containing the customer list.</returns>
    [HttpGet]
    [ProducesResponseType<CustomerListResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerListResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _customerUseCaseManager.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Deletes a customer by identifier.
    /// </summary>
    /// <param name="id">The customer identifier.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    /// <returns>The outcome of the deletion.</returns>
    [HttpDelete("{id}", Name = CustomerByIdRoute)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _customerUseCaseManager.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
