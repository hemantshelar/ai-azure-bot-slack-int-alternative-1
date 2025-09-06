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

            // Add a test section with a datepicker accessory for debugging
            blocks.Add(new SlackBlock
            {
                Type = "section",
                Text = new SlackText
                {
                    Type = "mrkdwn",
                    Text = "Pick a date for the deadline."
                },
                Accessory = new SlackAccessory
                {
                    Type = "datepicker",
                    InitialDate = "1990-04-28",
                    Placeholder = new SlackPlainText
                    {
                        Type = "plain_text",
                        Text = "Select a date",
                        Emoji = true
                    },
                    ActionId = "datepicker-action"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting Adaptive Card to Slack blocks");
            blocks.Clear();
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

        // Remove invalid properties from blocks before returning
        var cleanedBlocks = new List<SlackBlock>();
        foreach (var block in blocks)
        {
            cleanedBlocks.Add(CleanBlock(block));
        }
        return cleanedBlocks;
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
            Fields = fields,
            // Do not include Text property if Fields is present (Slack API requirement)
            Text = null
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
            Elements = elements,
            // Only context blocks can have Elements
            Text = null,
            Fields = null,
            Accessory = null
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
            },
            // Only section blocks can have Text
            Fields = null,
            Elements = null,
            Accessory = null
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
                        },
                        Fields = null,
                        Elements = null,
                        Accessory = null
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
                        },
                        Fields = null,
                        Elements = null,
                        Accessory = null
                    });
                    break;

                default:
                    _logger.LogWarning("Unsupported Adaptive Card action type: {ActionType}", action.Type);
                    break;
            }
        }

        return blocks;

    }

    /// <summary>
    /// Remove invalid properties from SlackBlock based on block type.
    /// </summary>
    private SlackBlock CleanBlock(SlackBlock block)
    {
        // Section: only Text, Fields, Accessory allowed (not Elements)
        if (block.Type == "section")
        {
            return new SlackBlock
            {
                Type = block.Type,
                Text = block.Text,
                Fields = block.Fields,
                Accessory = block.Accessory
            };
        }
        // Context: only Elements allowed
        else if (block.Type == "context")
        {
            return new SlackBlock
            {
                Type = block.Type,
                Elements = block.Elements
            };
        }
        // Divider: no extra properties
        else if (block.Type == "divider")
        {
            return new SlackBlock
            {
                Type = block.Type
            };
        }
        // Actions: only Elements allowed
        else if (block.Type == "actions")
        {
            return new SlackBlock
            {
                Type = block.Type,
                Elements = block.Elements
            };
        }
        // Others: return as is
        else
        {
            return block;
        }
    }
    }
// ...existing code...
