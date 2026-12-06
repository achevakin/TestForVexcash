using Domain.DynamicSettings.Application.Exceptions;
using DynamicSettingsModel = Domain.DynamicSettings.Domain.Models.DynamicSettings;

namespace Domain.DynamicSettings.Application.Caching;

/// <summary>
/// Shares the current snapshot and operation lock across settings manager scopes.
/// </summary>
internal sealed class DynamicSettingsCache : IDisposable
{
    private readonly SemaphoreSlim _operationLock = new(1, 1);
    private DynamicSettingsModel? _settings;

    /// <summary>
    /// Reads the current snapshot, or null if the cache has not been initialized.
    /// </summary>
    public DynamicSettingsModel? Read()
    {
        return Volatile.Read(ref _settings);
    }

    /// <summary>
    /// Publishes the snapshot while the caller holds the operation lock.
    /// </summary>
    /// <param name="settings">The settings snapshot to publish.</param>
    public void Publish(DynamicSettingsModel settings)
    {
        Volatile.Write(ref _settings, settings);
    }

    /// <summary>
    /// Acquires the operation lock immediately.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="DynamicSettingsBusyException">A settings operation is already in progress.</exception>
    public void EnterOperation(CancellationToken cancellationToken)
    {
        if (!_operationLock.Wait(0, cancellationToken))
        {
            throw new DynamicSettingsBusyException();
        }
    }

    /// <summary>
    /// Releases the operation lock.
    /// </summary>
    public void ExitOperation()
    {
        _operationLock.Release();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _operationLock.Dispose();
    }
}
