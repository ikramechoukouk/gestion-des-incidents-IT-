using Microsoft.AspNetCore.SignalR;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using GestionIncidents.Hubs;

public class SignalRBotAdapter : BotAdapter
{
    private readonly IHubContext<ChatHub> _hubContext;
    private readonly ILogger _logger;
    private readonly ConversationState _conversationState;

    public SignalRBotAdapter(IHubContext<ChatHub> hubContext, ILogger<SignalRBotAdapter> logger, ConversationState conversationState)
    {
        _hubContext = hubContext;
        _logger = logger;
        _conversationState = conversationState;
        
        OnTurnError = async (turnContext, exception) =>
        {
            _logger.LogError(exception, $"[OnTurnError] unhandled exception: {exception.Message}");
            await turnContext.SendActivityAsync("Oups. Something went wrong.");
            await _conversationState.DeleteAsync(turnContext).ConfigureAwait(false);
        };
    }
 
    public override async Task<InvokeResponse?> ProcessActivityAsync(ClaimsIdentity claimsIdentity, Activity activity, BotCallbackHandler callback, CancellationToken cancellationToken)
    {
        var turnContext = new TurnContext(this, activity);
        await RunPipelineAsync(turnContext, callback, cancellationToken);
        
        return null;
    }

    public override async Task<ResourceResponse[]> SendActivitiesAsync(ITurnContext turnContext, Activity[] activities, CancellationToken cancellationToken)
    {
        var resourceResponses = new ResourceResponse[activities.Length];
        for (int i = 0; i < activities.Length; i++)
        {
            var activity = activities[i];
            if (activity.Type == ActivityTypes.Message)
            {
                await _hubContext.Clients.Client(turnContext.Activity.Conversation.Id).SendAsync("ReceiveMessage", activity.Text, cancellationToken);
            }
            resourceResponses[i] = new ResourceResponse(activity.Id);
        }
        return resourceResponses;
    }
    
 
    public override Task<ResourceResponse> UpdateActivityAsync(ITurnContext turnContext, Activity activity, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ResourceResponse(activity.Id));
    }

    public override Task DeleteActivityAsync(ITurnContext turnContext, ConversationReference conversationReference, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}