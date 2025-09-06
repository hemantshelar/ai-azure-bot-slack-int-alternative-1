using SlackBotRelay.Models;

namespace SlackBotRelay.Converters;

public class AdaptiveCardConverter : IAdaptiveCardConverter
{
    private readonly ILogger<AdaptiveCardConverter> _logger;

    public AdaptiveCardConverter(ILogger<AdaptiveCardConverter> logger)
    {
        _logger = logger;
    }

    public List<SlackBlock> ConvertToSlackBlocks(AdaptiveCard adaptiveCard)
    {
        var blocks = new List<SlackBlock>();

        try
        {
            // Convert body elements
            foreach (var element in adaptiveCard.Body)
            {
                var convertedBlocks = ConvertElement(element);
                blocks.AddRange(convertedBlocks);
            }

            // Convert actions
            if (adaptiveCard.Actions != null && adaptiveCard.Actions.Any())
            {
                var actionBlocks = ConvertActions(adaptiveCard.Actions);
                blocks.AddRange(actionBlocks);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting Adaptive Card to Slack blocks");
            blocks.Add(new SlackBlock
            {
                Type = "section",
                Text = new SlackText
                {
                    Type = "mrkdwn",
                    Text = "Sorry, I couldn't display this card properly."
                }
            });
        }

        return blocks;
    }

    private List<SlackBlock> ConvertElement(AdaptiveElement element)
    {
        var blocks = new List<SlackBlock>();

        switch (element.Type.ToLower())
        {
            case "textblock":
                blocks.Add(ConvertTextBlock(element));
                break;

            case "factset":
                blocks.Add(ConvertFactSet(element));
                break;

            case "container":
                if (element.Items != null)
                {
                    foreach (var item in element.Items)
                    {
                        blocks.AddRange(ConvertElement(item));
                    }
                }
                break;

            case "columnset":
                if (element.Columns != null)
                {
                    blocks.Add(ConvertColumnSet(element.Columns));
                }
                break;

            case "image":
                blocks.Add(ConvertImage(element));
                break;

            default:
                _logger.LogWarning("Unsupported Adaptive Card element type: {ElementType}", element.Type);
                break;
        }

        return blocks;
    }

    private SlackBlock ConvertTextBlock(AdaptiveElement element)
    {
        var text = element.Text ?? "";
        
        // Apply formatting based on size and weight
        if (element.Size?.ToLower() == "large")
        {
            text = $"*{text}*";
        }
        
        if (element.Weight?.ToLower() == "bolder" || element.Weight?.ToLower() == "bolder")
        {
            text = $"*{text}*";
        }

        if (element.Color?.ToLower() == "attention")
        {
            text = $"⚠️ {text}";
        }
        else if (element.Color?.ToLower() == "good")
        {
            text = $"✅ {text}";
        }
        else if (element.Color?.ToLower() == "warning")
        {
            text = $"⚠️ {text}";
        }

        return new SlackBlock
        {
            Type = "section",
            Text = new SlackText
            {
                Type = "mrkdwn",
                Text = text
            }
        };
    }

    private SlackBlock ConvertFactSet(AdaptiveElement element)
    {
        if (element.Facts == null || !element.Facts.Any())
        {
            return new SlackBlock
            {
                Type = "section",
                Text = new SlackText
                {
                    Type = "mrkdwn",
                    Text = "No facts available"
                }
            };
        }

        var fields = element.Facts.Select(fact => new SlackText
        {
            Type = "mrkdwn",
            Text = $"*{fact.Title}*\n{fact.Value}"
        }).ToList();

        return new SlackBlock
        {
            Type = "section",
            Fields = fields
        };
    }

    private SlackBlock ConvertColumnSet(List<AdaptiveColumn> columns)
    {
        var elements = new List<SlackElement>();

        foreach (var column in columns)
        {
            var columnText = "";
            if (column.Items != null)
            {
                foreach (var item in column.Items)
                {
                    if (item.Type.ToLower() == "textblock" && !string.IsNullOrEmpty(item.Text))
                    {
                        columnText += item.Text + "\n";
                    }
                }
            }

            if (!string.IsNullOrEmpty(columnText.Trim()))
            {
                elements.Add(new SlackElement
                {
                    Type = "mrkdwn",
                    Text = new SlackText
                    {
                        Type = "mrkdwn",
                        Text = columnText.Trim()
                    }
                });
            }
        }

        return new SlackBlock
        {
            Type = "context",
            Elements = elements
        };
    }

    private SlackBlock ConvertImage(AdaptiveElement element)
    {
        // For images, we'll create a text block with a link
        // In a real implementation, you might want to upload the image to Slack
        var imageUrl = element.Text ?? "No image URL provided";
        
        return new SlackBlock
        {
            Type = "section",
            Text = new SlackText
            {
                Type = "mrkdwn",
                Text = $"🖼️ Image: <{imageUrl}|View Image>"
            }
        };
    }

    private List<SlackBlock> ConvertActions(List<AdaptiveAction> actions)
    {
        var blocks = new List<SlackBlock>();

        foreach (var action in actions)
        {
            switch (action.Type.ToLower())
            {
                case "action.openurl":
                    blocks.Add(new SlackBlock
                    {
                        Type = "section",
                        Text = new SlackText
                        {
                            Type = "mrkdwn",
                            Text = $"🔗 <{action.Url}|{action.Title}>"
                        }
                    });
                    break;

                case "action.submit":
                    blocks.Add(new SlackBlock
                    {
                        Type = "section",
                        Text = new SlackText
                        {
                            Type = "mrkdwn",
                            Text = $"📝 {action.Title}"
                        }
                    });
                    break;

                default:
                    _logger.LogWarning("Unsupported Adaptive Card action type: {ActionType}", action.Type);
                    break;
            }
        }

        return blocks;
    }
}
