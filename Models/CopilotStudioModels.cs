using System.Text.Json.Serialization;

namespace SlackBotRelay.Models;

public class CopilotStudioMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "message";

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("from")]
    public CopilotStudioUser From { get; set; } = new();

    [JsonPropertyName("channelData")]
    public Dictionary<string, object>? ChannelData { get; set; }
}

public class CopilotStudioUser
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class CopilotStudioResponse
{
    [JsonPropertyName("activities")]
    public List<CopilotStudioActivity> Activities { get; set; } = new();
}

public class CopilotStudioActivity
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("attachments")]
    public List<CopilotStudioAttachment>? Attachments { get; set; }

    [JsonPropertyName("from")]
    public CopilotStudioUser? From { get; set; }
}

public class CopilotStudioAttachment
{
    [JsonPropertyName("contentType")]
    public string ContentType { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public object? Content { get; set; }
}

public class AdaptiveCard
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "AdaptiveCard";

    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.3";

    [JsonPropertyName("body")]
    public List<AdaptiveElement> Body { get; set; } = new();

    [JsonPropertyName("actions")]
    public List<AdaptiveAction>? Actions { get; set; }
}

public class AdaptiveElement
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("size")]
    public string? Size { get; set; }

    [JsonPropertyName("weight")]
    public string? Weight { get; set; }

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("items")]
    public List<AdaptiveElement>? Items { get; set; }

    [JsonPropertyName("columns")]
    public List<AdaptiveColumn>? Columns { get; set; }

    [JsonPropertyName("facts")]
    public List<AdaptiveFact>? Facts { get; set; }
}

public class AdaptiveColumn
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "Column";

    [JsonPropertyName("width")]
    public string? Width { get; set; }

    [JsonPropertyName("items")]
    public List<AdaptiveElement> Items { get; set; } = new();
}

public class AdaptiveFact
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}

public class AdaptiveAction
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("data")]
    public object? Data { get; set; }
}
