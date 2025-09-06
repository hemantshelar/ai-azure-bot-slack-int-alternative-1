using SlackBotRelay.Models;

namespace SlackBotRelay.Converters;

public interface IAdaptiveCardConverter
{
    List<SlackBlock> ConvertToSlackBlocks(AdaptiveCard adaptiveCard);
}
