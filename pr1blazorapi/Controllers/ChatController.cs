using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Models;
using pr1blazorapi.Services;

namespace pr1blazorapi.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpGet]
        [Route("/chat/getMovieMessages")]
        public async Task<List<MovieMessage>> GetMovieMessages(int movieId)
        {
            return await _chatService.GetMovieMessages(movieId);
        }

        [HttpGet]
        [Route("/chat/getPrivateMessages")]
        public async Task<List<PrivateMessage>> GetPrivateMessages(int userId1, int userId2)
        {
            return await _chatService.GetPrivateMessages(userId1, userId2);
        }

        [HttpGet]
        [Route("/chat/getPrivateMessagesByUser")]
        public async Task<List<ChatInfo>> GetPrivateMessagesByUser(int userId)
        {
            return await _chatService.GetPrivateMessagesByUser(userId);
        }
    }
}
