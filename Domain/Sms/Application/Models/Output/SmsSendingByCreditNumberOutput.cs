namespace Domain.Sms.Application.Models.Output;

/// <summary>
/// Output of method for sending SMS by credit number
/// </summary>
public record struct SmsSendingByCreditNumberOutput
{
    /// <summary>
    /// Flag that SMS sended successfullty
    /// </summary>
    public required bool IsSended { get; init; }

    /// <summary>
    /// Out surrogate ID
    /// </summary>
    public required Guid Id { get; init; }
}
