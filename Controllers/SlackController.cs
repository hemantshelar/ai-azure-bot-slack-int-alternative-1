using Microsoft.AspNetCore.Mvc;
using SlackBotRelay.Models;
using SlackBotRelay.Services;
using System.Text.Json;

namespace SlackBotRelay.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SlackController : ControllerBase
{
    private readonly ISlackService _slackService;
    private readonly ICopilotStudioService _copilotStudioService;
    private readonly ILogger<SlackController> _logger;

    public SlackController(
        ISlackService slackService,
        ICopilotStudioService copilotStudioService,
        ILogger<SlackController> logger)
    {
        _slackService = slackService;
        _copilotStudioService = copilotStudioService;
        _logger = logger;
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook()
    {
        try
        {
            // Read the raw request body
            using var reader = new StreamReader(Request.Body);
            var rawBody = await reader.ReadToEndAsync();
            
            _logger.LogInformation("Raw request body: {RawBody}", rawBody);

            if (string.IsNullOrEmpty(rawBody))
            {
                _logger.LogWarning("Empty request body received");
                return BadRequest("Empty request body");
            }

            // Parse the JSON manually
            SlackEvent? slackEvent;
            try
            {
                slackEvent = System.Text.Json.JsonSerializer.Deserialize<SlackEvent>(rawBody);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse JSON: {RawBody}", rawBody);
                return BadRequest("Invalid JSON format");
            }

            if (slackEvent == null)
            {
                _logger.LogWarning("Failed to deserialize SlackEvent");
                return BadRequest("Failed to deserialize request");
            }

            _logger.LogInformation("Received Slack webhook event: {EventType}", slackEvent.Type);

            // Handle URL verification challenge
            if (slackEvent.Type == "url_verification")
            {
                _logger.LogInformation("Handling URL verification challenge: {Challenge}", slackEvent.Challenge);
                return Ok(new { challenge = slackEvent.Challenge });
            }

            // Handle message events
            if (slackEvent.Type == "event_callback" && slackEvent.Event != null)
            {
                var messageEvent = slackEvent.Event;

                // Ignore bot messages to prevent loops
                if (!string.IsNullOrEmpty(messageEvent.BotId))
                {
                    return Ok();
                }

                // Only process message events
                if (messageEvent.Type == "message" && !string.IsNullOrEmpty(messageEvent.Text))
                {
                    _logger.LogInformation("Processing message from user {UserId} in channel {ChannelId}: {Text}",
                        messageEvent.User, messageEvent.Channel, messageEvent.Text);

                    // Forward message to Copilot Studio bot
                    var botResponse = await _copilotStudioService.SendMessageAsync(
                        messageEvent.Text, 
                        messageEvent.User, 
                        messageEvent.Channel);

                    if (botResponse != null)
                    {
                        // Send response back to Slack
                        await _slackService.SendMessageAsync(
                            messageEvent.Channel, 
                            botResponse);
                    }
                }
            }

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Slack webhook");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    [HttpPost("test-message")]
    public async Task<IActionResult> TestMessage([FromBody] TestMessageRequest request)
    {
        try
        {
            _logger.LogInformation("Testing message send to channel: {Channel}", request.Channel);
            
            var result = await _slackService.SendMessageAsync(request.Channel, request.Message);
            
            return Ok(new { 
                success = result, 
                channel = request.Channel,
                message = request.Message,
                timestamp = DateTime.UtcNow 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing message send");
            return StatusCode(500, new { error = ex.Message });
        }
    }

}
