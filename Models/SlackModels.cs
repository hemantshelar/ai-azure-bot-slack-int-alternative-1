using System.Text.Json.Serialization;

namespace SlackBotRelay.Models;

public class SlackEvent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("event")]
    public SlackMessageEvent? Event { get; set; }

    [JsonPropertyName("challenge")]
    public string? Challenge { get; set; }

    [JsonPropertyName("token")]
    public string? Token { get; set; }
}

public class SlackMessageEvent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("channel")]
    public string Channel { get; set; } = string.Empty;

    [JsonPropertyName("user")]
    public string User { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("ts")]
    public string Timestamp { get; set; } = string.Empty;

    [JsonPropertyName("bot_id")]
    public string? BotId { get; set; }
}

public class SlackResponse
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("blocks")]
    public List<SlackBlock>? Blocks { get; set; }

    [JsonPropertyName("channel")]
    public string Channel { get; set; } = string.Empty;
}

public class SlackBlock
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public SlackText? Text { get; set; }

    [JsonPropertyName("elements")]
    public List<SlackElement>? Elements { get; set; }

    [JsonPropertyName("fields")]
    public List<SlackText>? Fields { get; set; }
}

public class SlackText
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "mrkdwn";

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class SlackElement
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public SlackText? Text { get; set; }

    [JsonPropertyName("action_id")]
    public string? ActionId { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public class TestMessageRequest
{
    [JsonPropertyName("channel")]
    public string Channel { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
