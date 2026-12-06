using Api.Sms.Models;
using Domain.Sms.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Sms.Controllers;

/// <summary>
/// Exposes HTTP endpoints for sending SMS messages.
/// </summary>
[ApiController]
[Route("api/sms")]
public sealed class SmsController(ISmsSendingUseCaseManager smsSendingUseCaseManager) : ControllerBase
{
    /// <summary>
    /// Sends an SMS to the customer associated with the given credit number.
    /// </summary>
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
}
