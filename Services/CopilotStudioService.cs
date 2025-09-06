using Microsoft.Extensions.Options;
using SlackBotRelay.Configuration;
using SlackBotRelay.Models;
using SlackBotRelay.Converters;
using System.Text;
using System.Text.Json;

namespace SlackBotRelay.Services;

public class CopilotStudioService : ICopilotStudioService
{
    private readonly HttpClient _httpClient;
    private readonly SlackBotRelayConfig _config;
    private readonly IAdaptiveCardConverter _adaptiveCardConverter;
    private readonly ILogger<CopilotStudioService> _logger;

    public CopilotStudioService(
        HttpClient httpClient,
        IOptions<SlackBotRelayConfig> config,
        IAdaptiveCardConverter adaptiveCardConverter,
        ILogger<CopilotStudioService> logger)
    {
        _httpClient = httpClient;
        _config = config.Value;
        _adaptiveCardConverter = adaptiveCardConverter;
        _logger = logger;
    }

    public async Task<SlackResponse?> SendMessageAsync(string message, string userId, string channelId)
    {
        try
        {
            // Create message for Copilot Studio
            var copilotMessage = new CopilotStudioMessage
            {
                Text = message,
                From = new CopilotStudioUser
                {
                    Id = userId,
                    Name = $"slack_user_{userId}"
                },
                ChannelData = new Dictionary<string, object>
                {
                    { "slack_channel", channelId },
                    { "slack_user", userId }
                }
            };

            var json = JsonSerializer.Serialize(copilotMessage, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // For now, we'll simulate a response since we don't have direct access to the bot
            // In a real implementation, you would need to use Direct Line or Bot Framework APIs
            _logger.LogInformation("Sending message to Copilot Studio bot: {Message}", message);

            // Simulate bot response - in real implementation, this would come from the bot
            var simulatedResponse = await SimulateBotResponse(message);

            if (simulatedResponse != null)
            {
                return await ConvertBotResponseToSlack(simulatedResponse);
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error communicating with Copilot Studio bot");
            return null;
        }
    }

    private async Task<SlackResponse?> ConvertBotResponseToSlack(CopilotStudioResponse botResponse)
    {
        try
        {
            var slackResponse = new SlackResponse();

            foreach (var activity in botResponse.Activities)
            {
                if (!string.IsNullOrEmpty(activity.Text))
                {
                    slackResponse.Text += activity.Text + "\n";
                }

                if (activity.Attachments != null)
                {
                    foreach (var attachment in activity.Attachments)
                    {
                        if (attachment.ContentType == "application/vnd.microsoft.card.adaptive" && 
                            attachment.Content is JsonElement jsonElement)
                        {
                            var rawJson = jsonElement.GetRawText();
                            _logger.LogInformation("Raw Adaptive Card JSON: {RawJson}", rawJson);
                            var adaptiveCard = JsonSerializer.Deserialize<AdaptiveCard>(rawJson);
                            _logger.LogInformation("Deserialized AdaptiveCard object: {@AdaptiveCard}", adaptiveCard);
                            if (adaptiveCard != null)
                            {
                                _logger.LogInformation("Converting Adaptive Card to Slack blocks: {@AdaptiveCard}", adaptiveCard);
                                var blocks = _adaptiveCardConverter.ConvertToSlackBlocks(adaptiveCard);
                                _logger.LogInformation("Converted Slack blocks: {@Blocks}", blocks);
                                if (slackResponse.Blocks == null)
                                    slackResponse.Blocks = new List<SlackBlock>();
                                
                                slackResponse.Blocks.AddRange(blocks);
                            }
                        }
                    }
                }
            }

            if (slackResponse.Blocks != null && slackResponse.Blocks.Any())
            {
                _logger.LogInformation("SlackResponse contains {BlockCount} blocks.", slackResponse.Blocks.Count);
            }
            else
            {
                _logger.LogWarning("SlackResponse contains no blocks after conversion.");
            }

            return slackResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting bot response to Slack format");
            return new SlackResponse { Text = "Sorry, I encountered an error processing your request." };
        }
    }

    private async Task<CopilotStudioResponse?> SimulateBotResponse(string message)
    {
        // This is a simulation - in real implementation, you would call the actual bot
        await Task.Delay(1000); // Simulate processing time

        var response = new CopilotStudioResponse();
        
        // Simple response simulation
        if (message.ToLower().Contains("hello") || message.ToLower().Contains("hi"))
        {
            response.Activities.Add(new CopilotStudioActivity
            {
                Type = "message",
                Text = "Hello! I'm your Copilot Studio bot. How can I help you today?",
                From = new CopilotStudioUser { Id = _config.CopilotStudio.BotId, Name = "Bot" }
            });
        }
        else if (message.ToLower().Contains("card") || message.ToLower().Contains("adaptive"))
        {
            // Simulate an Adaptive Card response
            var adaptiveCard = new AdaptiveCard
            {
                Body = new List<AdaptiveElement>
                {
                    new AdaptiveElement
                    {
                        Type = "TextBlock",
                        Text = "Here's an example Adaptive Card!",
                        Size = "Large",
                        Weight = "Bolder"
                    },
                    new AdaptiveElement
                    {
                        Type = "FactSet",
                        Facts = new List<AdaptiveFact>
                        {
                            new AdaptiveFact { Title = "Status", Value = "Active" },
                            new AdaptiveFact { Title = "Version", Value = "1.0" }
                        }
                    }
                },
                Actions = new List<AdaptiveAction>
                {
                    new AdaptiveAction
                    {
                        Type = "Action.OpenUrl",
                        Title = "Learn More",
                        Url = "https://docs.microsoft.com/en-us/adaptive-cards/"
                    }
                }
            };

            response.Activities.Add(new CopilotStudioActivity
            {
                Type = "message",
                Text = "Here's an Adaptive Card for you:",
                Attachments = new List<CopilotStudioAttachment>
                {
                    new CopilotStudioAttachment
                    {
                        ContentType = "application/vnd.microsoft.card.adaptive",
                        Content = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(adaptiveCard))
                    }
                },
                From = new CopilotStudioUser { Id = _config.CopilotStudio.BotId, Name = "Bot" }
            });
        }
        else
        {
            response.Activities.Add(new CopilotStudioActivity
            {
                Type = "message",
                Text = $"You said: {message}. I'm a simulated response from your Copilot Studio bot!",
                From = new CopilotStudioUser { Id = _config.CopilotStudio.BotId, Name = "Bot" }
            });
        }

        return response;
    }
}
