using Domain.DynamicSettings.Application.Caching;
using Domain.DynamicSettings.Application.Models.Input;
using Domain.DynamicSettings.Application.UseCases.Interfaces;
using Domain.DynamicSettings.Domain.Repositories;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Application.UseCases.Realizations;

/// <summary>
/// Reads and updates dynamic settings using a shared cache and operation lock.
/// </summary>
internal sealed class DynamicSettingsManager : IDynamicSettingsReader, IDynamicSettingsWriter
{
    private readonly IDynamicSettingsRepository _repository;
    private readonly DynamicSettingsCache _cache;

    /// <summary>
    /// Initializes the manager with the current scope's repository and the shared settings cache.
    /// </summary>
    /// <param name="repository">Loads and saves settings in the current scope.</param>
    /// <param name="cache">Shares the settings snapshot and operation lock across scopes.</param>
    public DynamicSettingsManager(IDynamicSettingsRepository repository, DynamicSettingsCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    /// <inheritdoc />
    public ValueTask<DynamicSettingsModel> GetAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = _cache.Read();
        return settings is null ? LoadAsync(cancellationToken) : ValueTask.FromResult(settings);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(DynamicSettingsPatchRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        _cache.EnterOperation(cancellationToken);
        try
        {
            var currentSettings = _cache.Read() ?? await LoadAndCacheAsync(cancellationToken);
            var updatedSettings = request.ApplyTo(currentSettings);
            await _repository.SaveAsync(updatedSettings, cancellationToken);
            _cache.Publish(updatedSettings);
        }
        finally
        {
            _cache.ExitOperation();
        }
    }

    /// <summary>
    /// Loads the first snapshot under the same lock used by updates.
    /// </summary>
    private async ValueTask<DynamicSettingsModel> LoadAsync(CancellationToken cancellationToken)
    {
        _cache.EnterOperation(cancellationToken);
        try
        {
            return _cache.Read() ?? await LoadAndCacheAsync(cancellationToken);
        }
        finally
        {
            _cache.ExitOperation();
        }
    }

    /// <summary>
    /// Reads and publishes the initial snapshot while the caller holds the operation lock.
    /// </summary>
    private async ValueTask<DynamicSettingsModel> LoadAndCacheAsync(CancellationToken cancellationToken)
    {
        var settings = await _repository.GetOrDefaultAsync(cancellationToken) ?? new DynamicSettingsModel();
        _cache.Publish(settings);
        return settings;
    }
}
