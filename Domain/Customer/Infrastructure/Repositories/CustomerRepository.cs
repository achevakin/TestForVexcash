using Dapper;
using Domain.Customer.Domain.Models;
using Domain.Customer.Domain.Repositories;
using Domain.Customer.Infrastructure.Repositories.Models;
using Domain.Infrastructure.Database;
using Domain.SharedKernel.ValueObjects;

namespace Domain.Customer.Infrastructure.Repositories;

/// <inheritdoc cref="ICustomerRepository"/>
internal sealed class CustomerRepository : ICustomerRepository
{
    private const string SelectCustomerSql = """
        SELECT id AS Id, name AS Name, phone AS Phone, credit_number AS CreditNumber,
               amount AS Amount, due_date AS DueDate
        FROM customers
        """;

    private readonly IDbConnectionManager _connectionManager;

    /// <summary>
    /// Initializes the repository with the scoped connection manager.
    /// </summary>
    /// <param name="connectionManager">Provides the connection for customer queries.</param>
    public CustomerRepository(IDbConnectionManager connectionManager)
    {
        _connectionManager = connectionManager;
    }

    /// <inheritdoc />
    public async Task<bool> TryAddAsync(CustomerModel customer, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO customers (id, name, phone, credit_number, amount, due_date)
            VALUES (@Id, @Name, @Phone, @CreditNumber, @Amount, @DueDate)
            ON CONFLICT (credit_number) DO NOTHING;
            """;

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var affectedRows = await connection.ExecuteAsync(sql, CustomerRow.FromDomain(customer));

        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CustomerModel>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = SelectCustomerSql + "\nORDER BY id;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var customerRowList = await connection.QueryAsync<CustomerRow>(sql);

        return customerRowList.Select(row => row.ToDomain()).ToList();
    }

    /// <inheritdoc />
    public async Task<CustomerModel> GetByCreditNumberAsync(CreditNumber creditNumber, CancellationToken cancellationToken)
    {
        const string sql = SelectCustomerSql + "\nWHERE credit_number = @CreditNumber;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var row = await connection.QuerySingleOrDefaultAsync<CustomerRow>(sql, new { CreditNumber = creditNumber });

        return row is null
            ? throw new KeyNotFoundException("Customer with the given credit number was not found.")
            : row.ToDomain();
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = "DELETE FROM customers WHERE id = @Id;";

        var connection = await _connectionManager.GetConnectionAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });

        return affectedRows == 1;
    }
}
