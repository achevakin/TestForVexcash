using Dapper;
using Domain.Infrastructure.Database;
using Domain.Sms.Domain.Templates.Exceptions;
using Domain.Sms.Domain.Templates.Models;
using Domain.Sms.Domain.Templates.Repositories.Interfaces;
using Domain.Sms.Domain.Templates.ValueObjects;
using Domain.Sms.Infrastracture.Repositories.Models;

namespace Domain.Sms.Infrastracture.Repositories;

/// <inheritdoc cref="ISmsTemplateRepository"/>
internal sealed class SmsTemplateRepository : ISmsTemplateRepository
{
    private const string SelectSmsTemplateSql = """
        SELECT id AS Id, alias AS Alias, text AS Text
        FROM sms_templates
        """;

    private readonly IDbConnectionManager _connectionManager;

    /// <summary>
    /// Initializes the repository with the scoped connection manager.
    /// </summary>
    /// <param name="connectionManager">Provides the connection for template queries.</param>
    public SmsTemplateRepository(IDbConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    /// <inheritdoc />
    public async Task<bool> TryAddAsync(SmsTemplate template, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO sms_templates (id, alias, text)
            VALUES (@Id, @Alias, @Text)
            ON CONFLICT (alias) DO NOTHING;
            """;

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, SmsTemplateRow.FromDomain(template), cancellationToken: cancellationToken);
        var affectedRows = await connection.ExecuteAsync(command);

        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task<SmsTemplate> GetByAliasAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        const string sql = SelectSmsTemplateSql + "\nWHERE alias = @Alias;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new { Alias = alias }, cancellationToken: cancellationToken);
        var row = await connection.QuerySingleOrDefaultAsync<SmsTemplateRow>(command);

        return row is null ? throw new SmsTemplateNotFoundException() : row.ToDomain();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SmsTemplate>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = SelectSmsTemplateSql + "\nORDER BY alias;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var templateRowList = await connection.QueryAsync<SmsTemplateRow>(command);

        return templateRowList.Select(row => row.ToDomain()).ToList();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(SmsTemplateAlias alias, string text, CancellationToken cancellationToken)
    {
        const string sql = "UPDATE sms_templates SET text = @Text WHERE alias = @Alias;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new { Alias = alias, Text = text }, cancellationToken: cancellationToken);
        var affectedRows = await connection.ExecuteAsync(command);
        if (affectedRows == 0)
        {
            throw new SmsTemplateNotFoundException();
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(SmsTemplateAlias alias, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM sms_templates WHERE alias = @Alias;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new { Alias = alias }, cancellationToken: cancellationToken);
        var affectedRows = await connection.ExecuteAsync(command);

        return affectedRows == 1;
    }
}
