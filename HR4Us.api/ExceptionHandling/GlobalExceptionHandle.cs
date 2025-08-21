
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HR4Us.api.ExceptionHandling;

public class GlobalExceptionHandleIMiddleware(ILogger<GlobalExceptionHandleIExceptionHandler> _logger,
    IProblemDetailsService problemDetailsService) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (BusinessExceptions bex)
        {
            _logger.LogError(bex, "Business exception occured");

            await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                Exception = bex,
                ProblemDetails = new ProblemDetails
                {
                    Title = "Business Error",
                    Detail = bex.Message,
                    Status = StatusCodes.Status400BadRequest,
                    Extensions = {
                        ["traceId"] = context.TraceIdentifier
                    }
                }
            });
        }
        catch (DataAccessExceptions daex)
        {
            _logger.LogError(daex, "Data access exception occurred");
             await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
             {
                 HttpContext = context,
                 Exception = daex,
                ProblemDetails = new ProblemDetails
                {
                    Title = "Data Access Error",
                    Detail = daex.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Extensions = {
                        ["traceId"] = context.TraceIdentifier
                    }
                }
             });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An Unexpected error occured");
             await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
             {
                 HttpContext = context,
                 Exception = ex,
                ProblemDetails = new ProblemDetails
                {
                    Title = "Unexpected error",
                    Detail = ex.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Extensions = {
                        ["traceId"] = context.TraceIdentifier
                    }
                }
             });
        }
    }
}

public class GlobalExceptionHandleIExceptionHandler(ILogger<GlobalExceptionHandleIExceptionHandler> _logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context,
        Exception ex,
        CancellationToken cancellationToken)
    {
        _logger.LogError(ex, "An Unexpected error occured");
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Title = "Unexpected error",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            }
        });
    }
}
