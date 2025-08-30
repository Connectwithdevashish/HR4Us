using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HR4Us.AuthApi.Helper.HandleException;

public class GlobalException(ILogger<GlobalException> _logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "An Unexpected error occured with traceid as {trace}", httpContext.TraceIdentifier);
        return problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Title = "Unexpected error",
                    Detail = exception.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Extensions = {
                        ["traceId"] = httpContext.TraceIdentifier
                    }
                }
            }
        );
    }
}
