using Domain.Sms.Domain.SmsSending.Enums;

namespace Domain.Sms.Domain.SmsSending.Exceptions;

/// <summary>
/// An SMS cannot transition from its current status to the requested status.
/// </summary>
public sealed class InvalidSmsStatusTransitionException : InvalidOperationException
{
    /// <summary>
    /// Initializes the exception with the statuses involved in the invalid transition.
    /// </summary>
    /// <param name="currentStatus">The status of the SMS when the transition was attempted.</param>
    /// <param name="requestedStatus">The requested destination status.</param>
    public InvalidSmsStatusTransitionException(SmsStatus currentStatus, SmsStatus requestedStatus)
        : base($"Cannot change SMS status from '{currentStatus}' to '{requestedStatus}'.")
    {
        CurrentStatus = currentStatus;
        RequestedStatus = requestedStatus;
    }

    /// <summary>
    /// The status of the SMS when the transition was attempted.
    /// </summary>
    public SmsStatus CurrentStatus { get; }

    /// <summary>
    /// The requested destination status.
    /// </summary>
    public SmsStatus RequestedStatus { get; }
}
