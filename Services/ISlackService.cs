using SlackBotRelay.Models;

namespace SlackBotRelay.Services;

public interface ISlackService
{
    Task<bool> SendMessageAsync(string channel, SlackResponse response);
    Task<bool> SendMessageAsync(string channel, string text);
    bool VerifySlackRequest(string requestBody, string signature, string timestamp);
}
