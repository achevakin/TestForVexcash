using System.Data;
using Dapper;
using Domain.SharedKernel.ValueObjects.Interfaces;

namespace Domain.Infrastructure.Dapper.TypeHandlers;

/// <summary>
/// Maps a value object whose underlying type is returned directly by the database provider.
/// </summary>
/// <typeparam name="TValueObject">The concrete value object type.</typeparam>
/// <typeparam name="TValue">The underlying database value type.</typeparam>
/// <param name="create">Creates the value object from its underlying value.</param>
internal sealed class ValueObjectTypeHandler<TValueObject, TValue>(Func<TValue, TValueObject> create)
    : SqlMapper.TypeHandler<TValueObject>
    where TValueObject : IValueObject<TValue>
{
    /// <inheritdoc />
    public override TValueObject Parse(object value)
    {
        return create((TValue)value);
    }

    /// <inheritdoc />
    public override void SetValue(IDbDataParameter parameter, TValueObject? value)
    {
        parameter.Value = value is null ? DBNull.Value : (object?)value.Value ?? DBNull.Value;
    }
}
