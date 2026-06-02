using Microsoft.AspNetCore.SignalR;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Schema;
using System.Threading.Tasks;

namespace GestionIncidents.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IBot _bot;
        private readonly BotAdapter _adapter;

        public ChatHub(IBot bot, BotAdapter adapter)
        {
            _bot = bot;
            _adapter = adapter;
        }

        public async Task SendMessage(string message)
        {
            var activity = new Activity
            {
                Type = ActivityTypes.Message,
                Text = message,
                From = new ChannelAccount { Id = "user", Name = "User" },
                Recipient = new ChannelAccount { Id = "bot", Name = "Bot" },
                ServiceUrl = "http://localhost",
                ChannelId = "signalr",
                Conversation = new ConversationAccount { Id = Context.ConnectionId },
            };
            
            await _adapter.ProcessActivityAsync(null, activity, _bot.OnTurnAsync, default);
        }
    }
}