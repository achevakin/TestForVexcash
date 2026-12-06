using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Api.Serialization;

/// <summary>
/// Binds a value object from a single query parameter.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class FromQueryValueObjectAttribute()
    : ModelBinderAttribute(typeof(StringValueObjectQueryModelBinder)), IFromQueryMetadata
{
    // API Explorer describes the value object as one parameter instead of expanding its properties.
    private static readonly BindingSource SingleQueryParameter =
        new(BindingSource.Query.Id, BindingSource.Query.DisplayName, isGreedy: true, isFromRequest: true);

    public override BindingSource BindingSource => SingleQueryParameter;
}
