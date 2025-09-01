using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.HttpLogging;

namespace OpenTelemetryLogging.Middlewares
{
    public class RedactingHttpLoggingMiddleware : IHttpLoggingInterceptor
    {

        private static readonly HashSet<string> _RedactedProperties = new(StringComparer.OrdinalIgnoreCase)
        {
            "Password",
            "CreditCard"
        };
        private static readonly string _Salt = "SaltAbc";
        private readonly ILogger<RedactingHttpLoggingMiddleware> logger;

        public RedactingHttpLoggingMiddleware(ILogger<RedactingHttpLoggingMiddleware> logger)
        {
            this.logger = logger;
        }

        public async ValueTask OnRequestAsync(HttpLoggingInterceptorContext logContext)
        {
            logContext.HttpContext.Request.EnableBuffering();

            var body = logContext.HttpContext.Request.Body;
            JsonNode rootNode = null;
            if (body.Length == 0)
            {
                logger.LogInformation(message: "The current request doesn't have a body");
                return;
            }
            try
            {
                rootNode = await JsonNode.ParseAsync(body);
            }
            catch (Exception ex)
            {
                logger.LogInformation(message: "Error has Occured");
                return;
            }

            ProcessJsonNode(rootNode);
            var redactedBody = rootNode.ToJsonString();
            logContext.HttpContext.Request.Body.Position = 0;

            logger.LogInformation("Request Body Redacted {redactedBody}", redactedBody);

            return;
        }



        public ValueTask OnResponseAsync(HttpLoggingInterceptorContext logContext)
        {
            return ValueTask.CompletedTask;
        }

        private void ProcessJsonNode(JsonNode node)
        {
            if (node is JsonObject obj)
            {

                foreach (var pair in obj.ToList())
                {
                    if (_RedactedProperties.Contains(pair.Key, StringComparer.OrdinalIgnoreCase) && pair.Value is not null)
                        obj[pair.Key] = $"**REDACTED** {_Salt}";

                    // Recursively handle nested objects/arrays
                    if (pair.Value is JsonObject || pair.Value is JsonArray)
                        ProcessJsonNode(pair.Value);
                }
            }
            else if (node is JsonArray arr)
            {
                foreach (var prop in arr)
                {
                    if (prop is JsonObject || prop is JsonArray)
                        ProcessJsonNode(prop);
                }
            }
        }
    }
}
