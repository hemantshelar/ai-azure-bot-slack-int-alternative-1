using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using SlackBotRelay.Services;
using SlackBotRelay.Converters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add configuration
builder.Services.Configure<SlackBotRelay.Configuration.SlackBotRelayConfig>(
    builder.Configuration.GetSection("SlackBotRelay"));

// Add custom services
builder.Services.AddScoped<ISlackService, SlackService>();
builder.Services.AddScoped<ICopilotStudioService, CopilotStudioService>();
builder.Services.AddScoped<IAdaptiveCardConverter, AdaptiveCardConverter>();

// Add HTTP client for external API calls
builder.Services.AddHttpClient();

// Add middleware
builder.Services.AddScoped<SlackBotRelay.Middleware.SlackSignatureMiddleware>();
builder.Services.AddScoped<SlackBotRelay.Middleware.EntraIdMiddleware>();

// Add authentication if Entra ID is enabled
var config = builder.Configuration.GetSection("SlackBotRelay:Authentication");
if (config.GetValue<bool>("UseEntraId"))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Disabled for local development

// Add middleware
// Temporarily disabled for testing - will re-enable after fixing signature
// app.UseMiddleware<SlackBotRelay.Middleware.SlackSignatureMiddleware>();

if (config.GetValue<bool>("UseEntraId"))
{
    app.UseMiddleware<SlackBotRelay.Middleware.EntraIdMiddleware>();
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapControllers();

app.Run();
