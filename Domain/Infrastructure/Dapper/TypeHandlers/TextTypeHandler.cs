using System.Data;
using Dapper;

namespace Domain.Infrastructure.Dapper.TypeHandlers;

/// <summary>
/// Maps a value type to a text column.
/// </summary>
/// <typeparam name="T">The value type to map.</typeparam>
/// <param name="format">Converts the value to its stored representation.</param>
/// <param name="parse">Reads the value from its stored representation.</param>
internal sealed class TextTypeHandler<T>(Func<T, string> format, Func<string, T> parse) : SqlMapper.TypeHandler<T>
    where T : struct
{
    /// <inheritdoc />
    public override T Parse(object value)
    {
        return parse((string)value);
    }

    /// <inheritdoc />
    public override void SetValue(IDbDataParameter parameter, T value)
    {
        parameter.DbType = DbType.String;
        parameter.Value = format(value);
    }
}
