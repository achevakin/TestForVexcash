using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.ValueObjects;

namespace Domain.Sms.Domain.Templates.Repositories.Interfaces;

/// <summary>
/// Stores SMS templates and looks them up by their unique aliases.
/// </summary>
internal interface ISmsTemplateRepository
{
    /// <summary>
    /// Stores a template if its alias is available.
    /// </summary>
    /// <returns><see langword="true"/> if the template was added.</returns>
    Task<bool> TryAddAsync(SmsTemplate template, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a template by its unique alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    Task<SmsTemplate> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all stored templates.
    /// </summary>
    Task<IReadOnlyList<SmsTemplate>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Updates the text of the template with the given alias.
    /// </summary>
    /// <exception cref="SmsTemplateNotFoundException">There is no template with the given alias.</exception>
    Task UpdateAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken);

    /// <summary>
    /// Deletes a template by its alias.
    /// </summary>
    /// <returns><see langword="true"/> if the template was deleted.</returns>
    Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken);
}
