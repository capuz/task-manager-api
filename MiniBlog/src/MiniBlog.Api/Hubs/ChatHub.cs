using Microsoft.AspNetCore.SignalR;
using MiniBlog.Core.Entities;
using MiniBlog.Core.Interfaces;

namespace MiniBlog.Api.Hubs;

public class ChatHub : Hub
{
    private readonly IChatRepository _chatRepository;
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(IChatRepository chatRepository, ILogger<ChatHub> logger)
    {
        _chatRepository = chatRepository;
        _logger = logger;
    }

    public async Task SendMessage(string userName, string message)
    {
        if (string.IsNullOrWhiteSpace(message) || message.Length > 500)
            return;

        var chatMessage = new ChatMessage
        {
            UserName = userName[..Math.Min(userName.Length, 50)],
            Message = message[..Math.Min(message.Length, 500)],
            UserId = Context.UserIdentifier
        };

        await _chatRepository.AddMessageAsync(chatMessage);
        _logger.LogInformation("Chat message from {User}: {Message}", userName, message);

        await Clients.All.SendAsync("ReceiveMessage", chatMessage.UserName, chatMessage.Message, chatMessage.SentAt);
    }

    public async Task JoinChat(string userName)
    {
        var messages = await _chatRepository.GetRecentMessagesAsync(30);
        await Clients.Caller.SendAsync("LoadHistory", messages);
        await Clients.Others.SendAsync("UserJoined", $"{userName} se uni\u00f3 al chat");
    }
}
