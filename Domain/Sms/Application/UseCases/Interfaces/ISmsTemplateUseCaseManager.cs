using Domain.Sms.Application.Exceptions;
using Domain.Sms.Application.Models.Input;
using Domain.Sms.Application.Models.Output;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Application.UseCases.Interfaces;

/// <summary>
/// Defines the use cases for managing SMS templates.
/// </summary>
public interface ISmsTemplateUseCaseManager
{
    /// <summary>
    /// Creates an SMS template.
    /// </summary>
    /// <exception cref="SmsTemplateAliasAlreadyExistsException">The alias already exists.</exception>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    Task<SmsTemplateInfoOutput> CreateAsync(SmsTemplateCreationInput input, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a template by alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    Task<SmsTemplateInfoOutput> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all SMS templates.
    /// </summary>
    Task<IReadOnlyList<SmsTemplateInfoOutput>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Updates the text of the template with the given alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    /// <exception cref="SmsTemplateUnknownPlaceholdersException">The text contains unsupported placeholders.</exception>
    Task UpdateAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a template by alias.
    /// </summary>
    /// <returns><see langword="true"/> if the template was deleted.</returns>
    Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);
}
