using System.Globalization;
using System.Text.Json.Nodes;
using Dapper;
using Domain.Infrastructure.Database;
using Domain.Sms.Domain.SmsSending.Models;
using Domain.Sms.Domain.SmsSending.Repositories;
using Domain.Sms.Domain.SmsSending.ValueObjects;
using Domain.Sms.Infrastracture.Repositories.Models;

namespace Domain.Sms.Infrastracture.Repositories;

/// <inheritdoc cref="ISmsRepository"/>
/// <param name="connectionManager">The manager that provides the database connection.</param>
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

    /// <inheritdoc />
    public async Task<SmsModel[]> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id AS Id, template_id AS TemplateId, phone AS Phone, text AS Text,
                   status AS Status, status_changed_date_utc AS StatusChangedDateUtc,
                   provider_data_json AS ProviderDataJson, provider_name AS ProviderName,
                   provider_sms_id AS ProviderSmsId, provider_error_code AS ProviderErrorCode,
                   provider_error_message AS ProviderErrorMessage
            FROM sms
            WHERE customer_id = @CustomerId
            ORDER BY status_changed_date_utc DESC, id DESC;
            """;

        var connection = await connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new { CustomerId = customerId }, cancellationToken: cancellationToken);
        var messageRowList = await connection.QueryAsync<SmsMessageRow>(command);
        return messageRowList.Select(row => new SmsModel
        {
            Id = row.Id,
            Status = row.Status,
            StatusChangedDateUtc = DateTime.Parse(row.StatusChangedDateUtc, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            Recipient = new SmsRecipient { Id = customerId, Phone = row.Phone },
            TemplateId = row.TemplateId,
            Text = row.Text,
            ProviderDataJson = row.ProviderDataJson is null ? null : JsonNode.Parse(row.ProviderDataJson)?.AsObject(),
            ProviderName = row.ProviderName,
            ProviderSmsId = row.ProviderSmsId,
            ProviderErrorCode = row.ProviderErrorCode,
            ProviderErrorMessage = row.ProviderErrorMessage,
        }).ToArray();
    }
}
