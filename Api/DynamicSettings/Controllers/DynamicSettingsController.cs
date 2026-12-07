using Api.DynamicSettings.Models;
using Domain.DynamicSettings.Application.Exceptions;
using Domain.DynamicSettings.Application.Models.Input;
using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.DynamicSettings.Controllers;

/// <summary>
/// Exposes HTTP endpoints for reading and updating dynamic settings.
/// </summary>
/// <param name="dynamicSettingsReader">Reads the current settings.</param>
/// <param name="dynamicSettingsWriter">Applies changes to the settings.</param>
[ApiController]
[Route("api/dynamic-settings")]
public sealed class DynamicSettingsController(
    IDynamicSettingsReader dynamicSettingsReader,
    IDynamicSettingsWriter dynamicSettingsWriter) : ControllerBase
{
    internal const string MergePatchMediaType = "application/merge-patch+json";

    /// <summary>
    /// Gets the current settings snapshot.
    /// </summary>
    /// <param name="cancellationToken">The request cancellation token.</param>
    [HttpGet]
    [ProducesResponseType<DynamicSettingsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DynamicSettingsResponse>> GetAsync(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await dynamicSettingsReader.GetAsync(cancellationToken);
            return new DynamicSettingsResponse(MessageBirdSettingsResponse.FromSettings(settings.MessageBird));
        }
        catch (DynamicSettingsBusyException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>
    /// Applies the supplied settings changes. Omitted members and null preserve current values.
    /// </summary>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    [HttpPatch]
    [Consumes(MergePatchMediaType)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<IActionResult> UpdateAsync(
        [FromBody] DynamicSettingsPatchRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await dynamicSettingsWriter.UpdateAsync(request, cancellationToken);
            return NoContent();
        }
        catch (DynamicSettingsBusyException exception)
        {
            return Problem(title: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}
