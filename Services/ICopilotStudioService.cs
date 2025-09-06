using SlackBotRelay.Models;

namespace SlackBotRelay.Services;

public interface ICopilotStudioService
{
    Task<SlackResponse?> SendMessageAsync(string message, string userId, string channelId);
}
