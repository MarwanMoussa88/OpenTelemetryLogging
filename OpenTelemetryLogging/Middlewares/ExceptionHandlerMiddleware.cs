using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Extensions;
using System.Net;
namespace OpenTelemetryLogging.Middlewares
{

    public class ExceptionHandlerMiddleware : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandlerMiddleware> logger;

        public ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger)
        {
            this.logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var statusCode = exception switch
            {
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                KeyNotFoundException => HttpStatusCode.NotFound,
                InvalidOperationException => HttpStatusCode.Conflict,
                System.ComponentModel.DataAnnotations.ValidationException => HttpStatusCode.BadRequest,
                _ => HttpStatusCode.InternalServerError
            };


            var problem = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = statusCode.GetDisplayName(),
                Type = $"https://httpstatuses.com/{statusCode}",
                Instance = httpContext.Request.Path
            };

            await httpContext.Response.WriteAsJsonAsync(problem);

            return await ValueTask.FromResult(true);
        }
    }
}
