# Slack Bot Relay Service

A .NET 8 relay service that integrates your Copilot Studio bot with Slack, converting Adaptive Cards to Slack Block Kit format.

## Features

- **Slack Integration**: Receives messages from Slack via webhooks
- **Copilot Studio Integration**: Forwards messages to your Copilot Studio bot
- **Adaptive Card Conversion**: Converts JSON Adaptive Cards to Slack-compatible Block Kit format
- **Authentication Support**: Supports both public access and Entra ID authentication
- **Security**: Slack signature verification for webhook security
- **Error Handling**: Comprehensive logging and error handling

## Prerequisites

- .NET 8 SDK
- A Slack app with bot permissions
- A Copilot Studio bot (currently using simulation mode)
- Azure subscription (for Entra ID authentication, if enabled)

## Configuration

1. Copy `appsettings.json` to `appsettings.Development.json` and update with your values:

```json
{
  "SlackBotRelay": {
    "Slack": {
      "SigningSecret": "your_slack_signing_secret_here",
      "BotToken": "xoxb-your-bot-token-here",
      "VerificationToken": "your_verification_token_here"
    },
    "CopilotStudio": {
      "BotEndpoint": "https://copilotstudio.microsoft.com/environments/Default-d71b85a1-bd52-4608-b997-4a1d5cd16f6a/bots/cr734_cluckAdvisor/canvas",
      "DirectLineSecret": "your_directline_secret_here",
      "BotId": "cr734_cluckAdvisor"
    },
    "Authentication": {
      "UseEntraId": false,
      "ClientId": "your_entra_id_client_id",
      "ClientSecret": "your_entra_id_client_secret",
      "TenantId": "your_tenant_id"
    }
  }
}
```

## Setup Instructions

### 1. Slack App Setup

1. Go to [Slack API](https://api.slack.com/apps) and create a new app
2. Enable the following OAuth scopes:
   - `chat:write`
   - `channels:read`
   - `groups:read`
   - `im:read`
   - `mpim:read`
3. Enable Events API and set the Request URL to your deployed service
4. Subscribe to `message.channels` and `message.groups` events
5. Install the app to your workspace
6. Copy the Bot User OAuth Token and Signing Secret

### 2. Deploy the Service

1. Build the project:

```bash
dotnet build
```

2. Run locally:

```bash
dotnet run
```

3. For production deployment, publish to Azure App Service or your preferred hosting platform

### 3. Configure Slack Webhook

1. Set your webhook URL in Slack: `https://your-domain.com/api/slack/webhook`
2. The service will automatically handle URL verification challenges

## API Endpoints

- `POST /api/slack/webhook` - Slack webhook endpoint
- `GET /api/slack/health` - Health check endpoint
- `GET /swagger` - API documentation (development only)

## Adaptive Card Support

The service converts the following Adaptive Card elements to Slack Block Kit:

- **TextBlock** → Section block with formatted text
- **FactSet** → Section block with fields
- **Container** → Multiple section blocks
- **ColumnSet** → Context block with multiple elements
- **Image** → Section block with image link
- **Actions** → Section blocks with links or buttons

## Authentication Modes

### Public Mode (Default)

- No authentication required
- Suitable for development and testing

### Entra ID Mode

- Set `UseEntraId: true` in configuration
- Requires valid JWT token in Authorization header
- Suitable for production environments

## Development Notes

### Current Limitations

1. **Bot Communication**: The service currently uses a simulation mode for Copilot Studio communication. To connect to a real bot, you'll need to:

   - Implement Direct Line or Bot Framework SDK integration
   - Replace the `SimulateBotResponse` method with actual bot communication

2. **Image Handling**: Images in Adaptive Cards are converted to links. For full image support, implement image upload to Slack.

3. **Complex Actions**: Some Adaptive Card actions may not have direct Slack equivalents.

### Next Steps for Production

1. **Real Bot Integration**: Replace simulation with actual Copilot Studio bot communication
2. **Image Upload**: Implement image upload to Slack for better visual experience
3. **Error Recovery**: Add retry logic and dead letter queues
4. **Monitoring**: Add Application Insights or similar monitoring
5. **Scaling**: Consider using Azure Service Bus for high-volume scenarios

## Troubleshooting

### Common Issues

1. **Slack Signature Verification Failed**

   - Check that the Signing Secret is correct
   - Ensure the webhook URL is accessible from Slack

2. **Bot Not Responding**

   - Verify the Bot Token has correct permissions
   - Check the channel ID format

3. **Adaptive Cards Not Displaying**
   - Check the JSON format of the Adaptive Card
   - Review the converter logs for unsupported elements

### Logs

The service uses structured logging. Check the console output or configured logging provider for detailed information.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.
