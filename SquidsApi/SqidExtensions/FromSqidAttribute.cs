using Microsoft.AspNetCore.Mvc;

namespace SquidsApi.SqidExtensions;

public class FromSqidAttribute : ModelBinderAttribute
{
    public FromSqidAttribute() : base(typeof(SqidBindModel)) { }
}
