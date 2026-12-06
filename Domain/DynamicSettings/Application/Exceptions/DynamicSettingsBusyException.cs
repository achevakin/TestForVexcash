namespace Domain.DynamicSettings.Application.Exceptions;

/// <summary>
/// Indicates that a settings load or update is already in progress.
/// </summary>
public sealed class DynamicSettingsBusyException : InvalidOperationException
{
    /// <summary>
    /// Initializes the exception for a concurrent settings operation.
    /// </summary>
    public DynamicSettingsBusyException()
        : base("A dynamic settings operation is already in progress.")
    {
    }
}
