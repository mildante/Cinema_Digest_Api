using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using pr1blazorapi.Data;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Models;

namespace pr1blazorapi.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }
        public async Task JoinMovieChat(int movieId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"movie_{movieId}");
        }
        public async Task SendMovieChatMessage(int movieId, int userId, string messageText)
        {
            var message = await _chatService.SendMovieMessage(movieId, userId, messageText);
            if (message == null) return;
            await Clients.Group($"movie_{movieId}").SendAsync("SendMovieMessage", message);
        }
        public async Task EditMovieMessage(int messageId, int userId, string newText, bool isAdmin)
        {
            var message = await _chatService.EditMovieMessage(messageId, userId, newText, isAdmin);
            if (message == null) return;
            await Clients.Group($"movie_{message.id_movie}").SendAsync("EditMovieMessage", message);
        }
        public async Task DeleteMovieMessage(int messageId, int userId, bool isAdmin)
        {
            var message = await _chatService.DeleteMovieMessage(messageId, userId, isAdmin);
            if (message == null) return;
            await Clients.Group($"movie_{message.id_movie}").SendAsync("DeleteMovieMessage", message);
        }
        public async Task JoinPrivateChat(int userId1, int userId2)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GetPrivateGroupName(userId1, userId2));
        }
        public async Task SendPrivateChatMessage(int senderId, int receiverId, string messageText)
        {
            var message = await _chatService.SendPrivateMessage(senderId, receiverId, messageText);
            if (message == null) return;
            await Clients.Group(GetPrivateGroupName(senderId, receiverId)).SendAsync("SendPrivateMessage", message);
        }
        public async Task EditPrivateMessage(int messageId, int userId, string newText, bool isAdmin)
        {
            var message = await _chatService.EditPrivateMessage(messageId, userId, newText, isAdmin);
            if (message == null) return;
            await Clients.Group(GetPrivateGroupName(message.id_user, message.id_receiver)).SendAsync("EditPrivateMessage", message);
        }
        public async Task DeletePrivateMessage(int messageId, int userId, bool isAdmin)
        {
            var message = await _chatService.DeletePrivateMessage(messageId, userId, isAdmin);
            if (message == null) return;
            await Clients.Group(GetPrivateGroupName(message.id_user, message.id_receiver)).SendAsync("DeletePrivateMessage", message);
        }

        private string GetPrivateGroupName(int userId1, int userId2)
        {
            var ids = new List<int> { userId1, userId2 };
            ids.Sort();
            return $"private_{ids[0]}_{ids[1]}";
        }

    }
}
