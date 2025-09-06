using Microsoft.Extensions.Options;
using SlackBotRelay.Configuration;
using SlackBotRelay.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SlackBotRelay.Services;

public class SlackService : ISlackService
{
    private readonly HttpClient _httpClient;
    private readonly SlackBotRelayConfig _config;
    private readonly ILogger<SlackService> _logger;

    public SlackService(
        HttpClient httpClient,
        IOptions<SlackBotRelayConfig> config,
        ILogger<SlackService> logger)
    {
        _httpClient = httpClient;
        _config = config.Value;
        _logger = logger;
    }

    public async Task<bool> SendMessageAsync(string channel, SlackResponse response)
    {
        try
        {
            // Log blocks count and content for debugging
            if (response.Blocks != null && response.Blocks.Count > 0)
            {
                _logger.LogInformation("SlackResponse.Blocks count: {Count}", response.Blocks.Count);
                _logger.LogInformation("SlackResponse.Blocks content: {Blocks}", System.Text.Json.JsonSerializer.Serialize(response.Blocks));
            }
            else
            {
                _logger.LogWarning("SlackResponse.Blocks is null or empty");
            }

            response.Channel = channel;
            
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, "https://slack.com/api/chat.postMessage")
            {
                Content = content
            };

            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", _config.Slack.BotToken);

            var httpResponse = await _httpClient.SendAsync(request);
            var responseContent = await httpResponse.Content.ReadAsStringAsync();

            _logger.LogInformation("Slack API Response - Status: {StatusCode}, Response: {Response}",
                httpResponse.StatusCode, responseContent);

            // Parse the response to check for errors
            try
            {
                var responseJson = JsonSerializer.Deserialize<JsonElement>(responseContent);
                if (responseJson.TryGetProperty("ok", out var okProperty) && okProperty.GetBoolean())
                {
                    _logger.LogInformation("Message sent successfully to Slack");
                }
                else
                {
                    _logger.LogError("Slack API returned error: {Response}", responseContent);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse Slack API response");
            }

            if (httpResponse.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully sent message to Slack channel {Channel}", channel);
                return true;
            }
            else
            {
                _logger.LogError("Failed to send message to Slack. Status: {StatusCode}, Response: {Response}",
                    httpResponse.StatusCode, responseContent);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to Slack");
            return false;
        }
    }

    public async Task<bool> SendMessageAsync(string channel, string text)
    {
        var response = new SlackResponse
        {
            Text = text
        };

        return await SendMessageAsync(channel, response);
    }

    public bool VerifySlackRequest(string requestBody, string signature, string timestamp)
    {
        try
        {
            var signingSecret = _config.Slack.SigningSecret;
            var baseString = $"v0:{timestamp}:{requestBody}";
            var signatureBaseString = Encoding.UTF8.GetBytes(baseString);
            var signingSecretBytes = Encoding.UTF8.GetBytes(signingSecret);

            using var hmac = new HMACSHA256(signingSecretBytes);
            var computedHash = hmac.ComputeHash(signatureBaseString);
            var computedSignature = "v0=" + Convert.ToHexString(computedHash).ToLower();

            return computedSignature == signature;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying Slack request signature");
            return false;
        }
    }
}
