using System.Globalization;
using Dapper;
using Domain.Infrastructure.Dapper.TypeHandlers;
using Domain.Infrastructure.Database;
using Domain.SharedKernel.ValueObjects;
using Domain.Sms.Domain.Templates.ValueObjects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Domain.Infrastructure.Dapper;

/// <summary>
/// Configures Dapper type mappings and registers database access services.
/// </summary>
internal static class DapperForStartup
{
    /// <summary>
    /// Registers the type handlers once for the application.
    /// </summary>
    static DapperForStartup()
    {
        // Preserve the text representation used for IDs and amounts in existing records.
        AddTextMapping<Guid>(static value => value.ToString("D"), Guid.Parse);
        AddTextMapping<decimal>(
            static value => value.ToString(CultureInfo.InvariantCulture),
            static text => decimal.Parse(text, CultureInfo.InvariantCulture));
        SqlMapper.AddTypeHandler(new ValueObjectTypeHandler<CreditNumber, string>(static value => new CreditNumber(value)));
        SqlMapper.AddTypeHandler(new ValueObjectTypeHandler<PhoneNumber, string>(static value => new PhoneNumber(value)));
        SqlMapper.AddTypeHandler(new ValueObjectTypeHandler<SmsTemplateAlias, string>(static value => new SmsTemplateAlias(value)));
    }

    /// <summary>
    /// Registers the scoped database connection manager used by Dapper repositories.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddDapperServices(this IServiceCollection services)
    {
        services.TryAddScoped<IDbConnectionManager, SqliteConnectionManager>();
        return services;
    }

    /// <summary>
    /// Replaces the default mapping for a value stored as database text.
    /// </summary>
    /// <typeparam name="T">The value type to map.</typeparam>
    /// <param name="format">Converts the value to its stored representation.</param>
    /// <param name="parse">Reads the value from its stored representation.</param>
    private static void AddTextMapping<T>(Func<T, string> format, Func<string, T> parse)
        where T : struct
    {
        SqlMapper.RemoveTypeMap(typeof(T));
        SqlMapper.AddTypeHandler(new TextTypeHandler<T>(format, parse));
    }
}
