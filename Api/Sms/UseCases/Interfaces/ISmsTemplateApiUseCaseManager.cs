using Api.Sms.Models;
using Domain.Sms.Application.Exceptions;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Api.Sms.UseCases.Interfaces;

/// <summary>
/// Defines the API use cases for managing SMS templates.
/// </summary>
public interface ISmsTemplateApiUseCaseManager
{
    /// <summary>
    /// Creates a template from the request.
    /// </summary>
    /// <exception cref="SmsTemplateAliasAlreadyExistsException">The alias already exists.</exception>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    Task<SmsTemplateResponse> CreateAsync(CreateSmsTemplateRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a template by alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    Task<SmsTemplateResponse> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all SMS templates.
    /// </summary>
    Task<SmsTemplateListResponse> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Updates the text of the template with the given alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    Task UpdateAsync(SmsTemplateAlias alias, UpdateSmsTemplateRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a template by alias.
    /// </summary>
    /// <returns><see langword="true"/> if the template was deleted.</returns>
    Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);
}
