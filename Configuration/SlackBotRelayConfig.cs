namespace SlackBotRelay.Configuration;

public class SlackBotRelayConfig
{
    public SlackConfig Slack { get; set; } = new();
    public CopilotStudioConfig CopilotStudio { get; set; } = new();
    public AuthenticationConfig Authentication { get; set; } = new();
}

public class SlackConfig
{
    public string SigningSecret { get; set; } = string.Empty;
    public string BotToken { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
}

public class CopilotStudioConfig
{
    public string BotEndpoint { get; set; } = string.Empty;
    public string DirectLineSecret { get; set; } = string.Empty;
    public string BotId { get; set; } = string.Empty;
}

public class AuthenticationConfig
{
    public bool UseEntraId { get; set; } = false;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
}
