using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr1blazorapi.Data;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Models;

namespace pr1blazorapi.Services
{
    public class ChatService : IChatService
    {
        private readonly ContextDb _contextDb;

        public ChatService(ContextDb contextDb)
        {
            _contextDb = contextDb;
        }

        public async Task<MovieMessage> SendMovieMessage(int movieId, int userId, string text)
        {
            var user = await _contextDb.Users
                .FirstOrDefaultAsync(x => x.id_user == userId);

            if (user == null)
                return null;

            var message = new MovieMessage()
            {
                text = text,
                created_at = DateTime.UtcNow,
                is_edited = false,
                id_user = userId,
                id_movie = movieId
            };

            _contextDb.MovieMessages.Add(message);
            await _contextDb.SaveChangesAsync();

            await _contextDb.Entry(message).Reference(x => x.sender).LoadAsync();

            return message;
        }

        public async Task<PrivateMessage> SendPrivateMessage(int senderId, int receiverId, string text)
        {
            var sender = await _contextDb.Users
                .FirstOrDefaultAsync(x => x.id_user == senderId);

            if (sender == null)
                return null;

            var receiver = await _contextDb.Users
                .FirstOrDefaultAsync(x => x.id_user == receiverId);

            if (receiver == null)
                return null;

            var message = new PrivateMessage
            {
                text = text,
                created_at = DateTime.UtcNow,
                is_edited = false,
                id_user = senderId,
                id_receiver = receiverId
            };

            _contextDb.PrivateMessages.Add(message);
            await _contextDb.SaveChangesAsync();

            await _contextDb.Entry(message).Reference(x => x.sender).LoadAsync();

            return message;
        }

        public async Task<MovieMessage?> EditMovieMessage(int messageId, int userId, string newText, bool isAdmin)
        {            
            var message = await _contextDb.MovieMessages
                .Include(x => x.sender)
                .FirstOrDefaultAsync(x => x.id_message == messageId);

            if (message == null)
                return null;

            if (message.id_user != userId && !isAdmin)
                return null;

            message.text = newText;
            message.updated_at = DateTime.UtcNow;
            message.is_edited = true;

            await _contextDb.SaveChangesAsync();

            return message;
        }
        public async Task<PrivateMessage?> EditPrivateMessage(int messageId, int userId, string newText, bool isAdmin)
        {
            var message = await _contextDb.PrivateMessages
                .Include(x => x.sender)
                .FirstOrDefaultAsync(x => x.id_message == messageId);

            if (message == null)
                return null;

            if (message.id_user != userId && !isAdmin)
                return null;

            if (string.IsNullOrWhiteSpace(newText))
                return null;

            message.text = newText;
            message.updated_at = DateTime.UtcNow;
            message.is_edited = true;

            await _contextDb.SaveChangesAsync();

            return message;
        }
        public async Task<MovieMessage> DeleteMovieMessage(int messageId, int userId, bool isAdmin)
        {
            var message = await _contextDb.MovieMessages.Include(x => x.sender)
                .FirstOrDefaultAsync(x => x.id_message == messageId);

            if (message == null)
                return null;

            if (message.id_user != userId && !isAdmin)
                return null;

            _contextDb.MovieMessages.Remove(message);
            await _contextDb.SaveChangesAsync();

            return message;
        }
        public async Task<PrivateMessage?> DeletePrivateMessage(int messageId, int userId, bool isAdmin)
        {
            var message = await _contextDb.PrivateMessages
                .Include(x => x.sender)
                .FirstOrDefaultAsync(x => x.id_message == messageId);

            if (message == null)
                return null;

            if (message.id_user != userId && !isAdmin)
                return null;

            _contextDb.PrivateMessages.Remove(message);
            await _contextDb.SaveChangesAsync();

            return message;
        }

        public async Task<List<MovieMessage>> GetMovieMessages(int movieId)
        {
            return await _contextDb.MovieMessages
                .Where(x => x.id_movie == movieId)
                .Include(x => x.sender)
                .OrderBy(x => x.created_at)
                .ToListAsync();
        }

        public async Task<List<PrivateMessage>> GetPrivateMessages(int userId1, int userId2)
        {
            return await _contextDb.PrivateMessages
                .Where(x => (x.id_user == userId1 && x.id_receiver == userId2) ||
                             (x.id_user == userId2 && x.id_receiver == userId1))
                .Include(x => x.sender)
                .OrderBy(x => x.created_at)
                .ToListAsync();
        }

        public async Task<List<ChatInfo>> GetPrivateMessagesByUser(int userId)
        {
            var privateChats = await _contextDb.PrivateMessages
                .Where(x => x.id_user == userId || x.id_receiver == userId)
                .Include(x => x.sender).Include(x => x.receiver)
                .OrderBy(x => x.created_at)
                .ToListAsync();

            var dialogs = privateChats
                .GroupBy(x => x.id_user == userId ? x.id_receiver : x.id_user)
                .Select(g =>
                {
                    var lastMessage = g.OrderByDescending(x => x.created_at).First();

                    var otherUser = lastMessage.id_user == userId
                        ? lastMessage.receiver
                        : lastMessage.sender;

                    return new ChatInfo
                    {
                        user_id = otherUser.id_user,
                        email = otherUser.email,
                        last_message = lastMessage.text,
                        last_message_date = lastMessage.created_at,
                    };
            })
            .OrderByDescending(x => x.last_message_date)
            .ToList();

            return dialogs;
        }
    }
}