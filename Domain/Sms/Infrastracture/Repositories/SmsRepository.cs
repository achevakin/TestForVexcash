using System.Globalization;
using Dapper;
using Domain.Infrastructure.Database;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Repositories;

namespace Domain.Sms.Infrastracture.Repositories;

/// <inheritdoc cref="ISmsRepository"/>
internal sealed class SmsRepository(IDbConnectionManager connectionManager) : ISmsRepository
{
    /// <inheritdoc />
    public async Task AddAsync(SmsModel sms)
    {
        const string sql = """
            INSERT INTO sms (
                id, status, status_changed_date_utc, customer_id, phone, template_id, text,
                provider_data_json, provider_name, provider_sms_id, provider_error_code, provider_error_message)
            VALUES (
                @Id, @Status, @StatusChangedDateUtc, @CustomerId, @Phone, @TemplateId, @Text,
                @ProviderDataJson, @ProviderName, @ProviderSmsId, @ProviderErrorCode, @ProviderErrorMessage);
            """;

        var parameters = new
        {
            sms.Id,
            Status = (int)sms.Status,
            StatusChangedDateUtc = sms.StatusChangedDateUtc.ToString("O", CultureInfo.InvariantCulture),
            CustomerId = sms.Recipient.Id,
            sms.Recipient.Phone,
            sms.TemplateId,
            sms.Text,
            ProviderDataJson = sms.ProviderDataJson?.ToJsonString(),
            sms.ProviderName,
            sms.ProviderSmsId,
            sms.ProviderErrorCode,
            sms.ProviderErrorMessage,
        };
        var connection = await connectionManager.GetConnectionAsync(CancellationToken.None);
        await connection.ExecuteAsync(sql, parameters);
    }

    /// <inheritdoc />
    public async Task SaveAsync(SmsModel sms)
    {
        const string sql = """
            UPDATE sms
            SET status = @Status,
                status_changed_date_utc = @StatusChangedDateUtc,
                provider_data_json = @ProviderDataJson,
                provider_name = @ProviderName,
                provider_sms_id = @ProviderSmsId,
                provider_error_code = @ProviderErrorCode,
                provider_error_message = @ProviderErrorMessage
            WHERE id = @Id;
            """;

        var parameters = new
        {
            sms.Id,
            Status = (int)sms.Status,
            StatusChangedDateUtc = sms.StatusChangedDateUtc.ToString("O", CultureInfo.InvariantCulture),
            ProviderDataJson = sms.ProviderDataJson?.ToJsonString(),
            sms.ProviderName,
            sms.ProviderSmsId,
            sms.ProviderErrorCode,
            sms.ProviderErrorMessage,
        };
        var connection = await connectionManager.GetConnectionAsync(CancellationToken.None);
        await connection.ExecuteAsync(sql, parameters);
    }
}
