using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Models;

namespace pr1blazorapi.Interfaces
{
    public interface IChatService
    {
        Task<MovieMessage> SendMovieMessage(int movieId, int userId, string text);
        Task<MovieMessage?> EditMovieMessage(int messageId, int userId, string newText, bool isAdmin);
        Task<MovieMessage> DeleteMovieMessage(int messageId, int userId, bool isAdmin);
        Task<List<MovieMessage>> GetMovieMessages(int movieId);
        Task<PrivateMessage?> SendPrivateMessage(int senderId, int receiverId, string text);
        Task<PrivateMessage?> EditPrivateMessage(int messageId, int userId, string newText, bool isAdmin);
        Task<PrivateMessage?> DeletePrivateMessage(int messageId, int userId, bool isAdmin);
        Task<List<PrivateMessage>> GetPrivateMessages(int userId1, int userId2);
        Task<List<ChatInfo>> GetPrivateMessagesByUser(int userId);

    }
}
