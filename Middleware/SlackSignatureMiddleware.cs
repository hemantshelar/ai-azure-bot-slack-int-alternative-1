using Microsoft.Extensions.Options;
using SlackBotRelay.Configuration;
using SlackBotRelay.Services;
using System.Text;

namespace SlackBotRelay.Middleware;

public class SlackSignatureMiddleware
{
    private readonly RequestDelegate _next;
    private readonly SlackBotRelayConfig _config;
    private readonly ILogger<SlackSignatureMiddleware> _logger;

    public SlackSignatureMiddleware(
        RequestDelegate next,
        IOptions<SlackBotRelayConfig> config,
        ILogger<SlackSignatureMiddleware> logger)
    {
        _next = next;
        _config = config.Value;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only apply signature verification to Slack webhook endpoints
        if (context.Request.Path.StartsWithSegments("/api/slack/webhook"))
        {
            var signature = context.Request.Headers["X-Slack-Signature"].FirstOrDefault();
            var timestamp = context.Request.Headers["X-Slack-Request-Timestamp"].FirstOrDefault();

            // Skip signature verification for URL verification challenges
            if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(timestamp))
            {
                _logger.LogInformation("Skipping signature verification for URL verification challenge");
                await _next(context);
                return;
            }

            // Read the request body
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;

            _logger.LogInformation("Verifying signature: {Signature}, Timestamp: {Timestamp}, Body: {Body}", 
                signature, timestamp, body);

            // Verify the signature
            var slackService = context.RequestServices.GetRequiredService<ISlackService>();
            if (!slackService.VerifySlackRequest(body, signature, timestamp))
            {
                _logger.LogWarning("Invalid Slack signature - Signature: {Signature}, Timestamp: {Timestamp}, Body: {Body}", 
                    signature, timestamp, body);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }
        }

        await _next(context);
    }
}
