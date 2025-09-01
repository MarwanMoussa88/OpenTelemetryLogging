using Microsoft.AspNetCore.HttpLogging;
using OpenTelemetryLogging.Middlewares;

namespace OpenTelemetryLogging.Extensions
{
    public static class DependencyInjection
    {
        public static IHostApplicationBuilder ConfigureSwagger(this IHostApplicationBuilder builder)
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            return builder;
        }

        public static IHostApplicationBuilder ConfigureExceptionHandling(this IHostApplicationBuilder builder)
        {
            if (!builder.Environment.IsDevelopment())
                builder.Services.AddExceptionHandler<ExceptionHandlerMiddleware>();
            builder.Services.AddProblemDetails();

            return builder;
        }

        public static IHostApplicationBuilder ConfigureLogging(this IHostApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IHttpLoggingInterceptor,RedactingHttpLoggingMiddleware>();
            builder.Logging.ClearProviders();
            builder.Services.AddHttpLogging(options =>
            {
                options.LoggingFields = HttpLoggingFields.None;

            });
            builder.Logging.AddJsonConsole(options =>
            {
                options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions
                {
                    Indented = true
                };
            });

            return builder;
        }

        public static IHostApplicationBuilder ConfigureCors(this IHostApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyHeader();
                    policy.AllowAnyMethod();
                    policy.AllowAnyOrigin();
                });
            });

            return builder;
        }

        public static IHostApplicationBuilder RegisterServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddAuthorization();
            builder.ConfigureSwagger();
            builder.ConfigureExceptionHandling();
            builder.ConfigureLogging();
            builder.ConfigureCors();
            return builder;
        }
    }
}
