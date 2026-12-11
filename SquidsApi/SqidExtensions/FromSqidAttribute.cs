using Microsoft.AspNetCore.Mvc;

namespace SquidsApi.SqidExtensions;

/// <summary>
/// Model binder attribute to indicate that a parameter should be bound from a Sqid string in the request, 
/// and automatically decoded into an integer ID using the Sqids algorithm.
/// </summary>
public class FromSqidAttribute : ModelBinderAttribute
{
    public FromSqidAttribute() : base(typeof(SqidBindModel)) { }
}
