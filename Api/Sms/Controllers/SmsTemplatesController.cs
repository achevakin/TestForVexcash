using Api.Sms.Models;
using Api.Sms.UseCases.Interfaces;
using Api.Validation;
using Domain.Sms.Application.Exceptions;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace Api.Sms.Controllers;

/// <summary>
/// Exposes HTTP endpoints for managing SMS templates.
/// </summary>
[ApiController]
[Route("api/sms-templates")]
public sealed class SmsTemplatesController : ControllerBase
{
    private const string SmsTemplateByAliasPath = "by-alias";
    private const string SmsTemplateByAliasRoute = "SmsTemplateByAlias";

    private readonly ISmsTemplateApiUseCaseManager _smsTemplateUseCaseManager;

    /// <summary>
    /// Initializes the controller with the SMS template API use cases.
    /// </summary>
    /// <param name="smsTemplateUseCaseManager">The API use case manager.</param>
    public SmsTemplatesController(ISmsTemplateApiUseCaseManager smsTemplateUseCaseManager)
    {
        _smsTemplateUseCaseManager = smsTemplateUseCaseManager;
    }

    /// <summary>
    /// Creates an SMS template.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<SmsTemplateResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SmsTemplateResponse>> CreateAsync(
        CreateSmsTemplateRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var template = await _smsTemplateUseCaseManager.CreateAsync(request, cancellationToken);
            return CreatedAtRoute(SmsTemplateByAliasRoute, new { alias = template.Alias.Value }, template);
        }
        catch (SmsTemplateAliasAlreadyExistsException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
        catch (SmsTemplateUnknownPlaceholdersException exception)
        {
            ModelState.AddModelError("text", exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    /// <summary>
    /// Gets all SMS templates.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<SmsTemplateListResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SmsTemplateListResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _smsTemplateUseCaseManager.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// Gets an SMS template by alias.
    /// </summary>
    [HttpGet(SmsTemplateByAliasPath, Name = SmsTemplateByAliasRoute)]
    [ProducesResponseType<SmsTemplateResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SmsTemplateResponse>> GetByAliasAsync(
        [FromQuery, RequiredValueObject<string>] SmsTemplateAlias alias,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _smsTemplateUseCaseManager.GetByAliasAsync(alias, cancellationToken);
        }
        catch (SmsTemplateNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Replaces the text of an SMS template by alias.
    /// </summary>
    [HttpPut(SmsTemplateByAliasPath)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        [FromQuery, RequiredValueObject<string>] SmsTemplateAlias alias,
        UpdateSmsTemplateRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _smsTemplateUseCaseManager.UpdateAsync(alias, request, cancellationToken);
            return NoContent();
        }
        catch (SmsTemplateNotFoundException)
        {
            return NotFound();
        }
        catch (SmsTemplateUnknownPlaceholdersException exception)
        {
            ModelState.AddModelError("text", exception.Message);
            return ValidationProblem(ModelState);
        }
    }

    /// <summary>
    /// Deletes an SMS template by alias.
    /// </summary>
    [HttpDelete(SmsTemplateByAliasPath)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(
        [FromQuery, RequiredValueObject<string>] SmsTemplateAlias alias,
        CancellationToken cancellationToken)
    {
        var deleted = await _smsTemplateUseCaseManager.DeleteAsync(alias, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
