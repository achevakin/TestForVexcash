using Api.Serialization;
using Api.Sms.Models;
using Api.Sms.UseCases.Interfaces;
using Api.Validation;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Sms.Controllers;

/// <summary>
/// Exposes HTTP endpoints for sending SMS messages and reading their history.
/// </summary>
/// <param name="smsSendingUseCaseManager">The use case that sends an SMS.</param>
/// <param name="smsHistoryUseCaseManager">The API use case that reads SMS history.</param>
[ApiController]
[Route("api/sms")]
public sealed class SmsController(
    ISmsSendingUseCaseManager smsSendingUseCaseManager,
    ISmsHistoryApiUseCaseManager smsHistoryUseCaseManager) : ControllerBase
{
    /// <summary>
    /// Sends an SMS to the customer associated with the given credit number.
    /// </summary>
    /// <param name="request">The credit number and template alias to use.</param>
    [HttpPost("send")]
    [ProducesResponseType<SendSmsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SendSmsResponse>> SendAsync(SendSmsRequest request)
    {
        try
        {
            var result = await smsSendingUseCaseManager.SendForCreditNumberAsync(
                request.CreditNumber,
                request.TemplateAlias);
            return new SendSmsResponse(result.Id, result.IsSended);
        }
        catch (KeyNotFoundException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }

    /// <summary>
    /// Gets the SMS history for the customer associated with the given credit number.
    /// </summary>
    /// <param name="creditNumber">The customer's credit number.</param>
    /// <param name="cancellationToken">The token that cancels the request.</param>
    [HttpGet("by-credit-number")]
    [ProducesResponseType<SmsMessageResponse[]>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SmsMessageResponse[]>> GetByCreditNumberAsync(
        [FromQueryValueObject, RequiredValueObject<string>] CreditNumber creditNumber,
        CancellationToken cancellationToken)
    {
        try
        {
            return await smsHistoryUseCaseManager.GetByCreditNumberAsync(creditNumber, cancellationToken);
        }
        catch (KeyNotFoundException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }
}
