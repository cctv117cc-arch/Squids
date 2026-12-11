using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SquidsApi.Exceptions;

public class InvalidSqidException : Exception
{
    public InvalidSqidException(string message) : base(message) { }
}

public sealed class SqidExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not InvalidSqidException)
        {
            return false; 
        }

        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

        //await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        //{
        //    Status = StatusCodes.Status404NotFound,
        //    Title = "Not Found",
        //    Detail = "Not Found"
        //}, cancellationToken);
        httpContext.Response.Redirect("/404");

        return true;
    }
}
