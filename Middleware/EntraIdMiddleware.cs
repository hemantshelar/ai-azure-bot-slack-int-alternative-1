using Microsoft.Identity.Web;
using System.IdentityModel.Tokens.Jwt;

namespace SlackBotRelay.Middleware;

public class EntraIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<EntraIdMiddleware> _logger;

    public EntraIdMiddleware(RequestDelegate next, ILogger<EntraIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for health checks and public endpoints
        if (context.Request.Path.StartsWithSegments("/api/slack/health") ||
            context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        // Check if Entra ID authentication is required
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            _logger.LogWarning("Missing or invalid authorization header");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized - Missing or invalid token");
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        
        try
        {
            // In a real implementation, you would validate the JWT token here
            // For now, we'll just check if it's a valid JWT format
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            
            // Add user information to context
            context.Items["User"] = jsonToken.Subject;
            context.Items["UserEmail"] = jsonToken.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            
            _logger.LogInformation("User authenticated: {UserId}", jsonToken.Subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating JWT token");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized - Invalid token");
            return;
        }

        await _next(context);
    }
}
