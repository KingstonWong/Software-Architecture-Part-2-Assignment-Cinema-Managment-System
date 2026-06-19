using Cinema_Assignment.Model;
using Cinema_Assignment.SignalRService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Cinema_Assignment.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    public class ChatFunctionController : Controller
    {
        private readonly AppDbContext _db;
        public IConfiguration _configuration;
        private readonly IHubContext<ChatHub, IChatClient> _hubContext;

        public ChatFunctionController(IHubContext<ChatHub, IChatClient> hubContext, IConfiguration configuration, AppDbContext db)
        {
            _configuration = configuration;
            _hubContext = hubContext;
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory(string userId)
        {
            var chats = await _db.ConversationTable
                .Where(c => c.SenderId == userId || c.ReceiverId == userId)
                .OrderBy(c => c.SentTime)
                .ToListAsync();

            return Ok(chats);
        }

        [HttpGet]
        public IActionResult GetActiveUsers()
        {
            var currentUserId = User.FindFirst("userId")?.Value;

            var connectedUserIds = ChatHub.ActiveUsers.Keys.ToList();

            var customerUsers = _db.UserTable
                .Where(u => connectedUserIds.Contains(u.UserId) && u.Role == "User")
                .Select(u => new { userId = u.UserId, userName = u.UserName })
                .ToList();

            return Ok(customerUsers);
        }

        [HttpGet]
        public IActionResult GetAllChatUsers()
        {
            // Get all user IDs who have conversations
            var chatUserIds = _db.ConversationTable
                .Select(c => c.SenderId)
                .Union(_db.ConversationTable.Select(c => c.ReceiverId))
                .Distinct()
                .ToList();

            // Get user info from DB
            var usersFromDb = _db.UserTable
                .Where(u => chatUserIds.Contains(u.UserId) && u.Role == "User")
                .ToList(); 

            // Apply online/offline flag in memory
            var users = usersFromDb
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    IsOnline = ChatHub.ActiveUsers.ContainsKey(u.UserId)
                })
                .OrderByDescending(u => u.IsOnline) // Online users first
                .ToList();

            return Ok(users);
        }


        [HttpGet]
        public IActionResult GetAdminId()
        {
            var admin = _db.UserTable.FirstOrDefault(u => u.Role == "Admin");
            if (admin == null)
                return NotFound("Admin not found");

            return Ok(new { adminId = admin.UserId });
        }


        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] Conversation message)
        {
            if (message == null || string.IsNullOrEmpty(message.Message))
                return BadRequest("Message content required.");

            message.SentTime = DateTime.Now;
            _db.ConversationTable.Add(message);
            await _db.SaveChangesAsync();

            if (ChatHub.ActiveUsers.TryGetValue(message.ReceiverId, out var receiverConnectionId))
            {
                await _hubContext.Clients.Client(receiverConnectionId)
                    .ReceiveMessage(message.SenderId, message.Message, message.SentTime);
            }

            if (ChatHub.ActiveUsers.TryGetValue(message.SenderId, out var senderConnectionId))
            {
                await _hubContext.Clients.Client(senderConnectionId)
                    .ReceiveMessage(message.SenderId, message.Message, message.SentTime);
            }

            return Ok(new { success = true });
        }

        //[HttpGet]
        //public IActionResult GetAllConnectedUser()
        //{
        //    var users = Model.Database.ConnectedUsers;
        //    return Ok(users);
        //}

        //// Send Message To All
        //[HttpPost]
        //public IActionResult SendMessageToAll(string Message)
        //{
        //    _hubContext.Clients.All.SendAsync("To All Users", Message);
        //    return Ok("Web Socket Send Successful.");
        //}

        //// * IMPORTANT * This function need to do in assignment...
        //// Share the product to specific person
        //[HttpPost]
        //public IActionResult ShareProductConnectionId(string ProductName, string ConnectionId)
        //{
        //    _hubContext.Clients.Client(ConnectionId).SendAsync("Share Product", ProductName);
        //    return Ok("Web Socket Send Successful.");
        //}

        //// Send Message To A Specific Person
        //[HttpPost]
        //public IActionResult SendMessageByConnectionId(string ConnectionId, string Message)
        //{
        //    _hubContext.Clients.Client(ConnectionId).SendAsync("To Specific Users", Message);
        //    return Ok("Web Socket Send Successful.");
        //}

        //[HttpDelete("ConnectionId")]
        //public IActionResult DisconnectUser(string ConnectionId)
        //{
        //    _hubContext.Clients.Client(ConnectionId).SendAsync("To Specific User", "Drop Connection");
        //    return Ok("Web Socket Send Successful.");
        //}

        //[HttpPost]
        //public IActionResult SendToGroup(string GroupName, string Message)
        //{
        //    _hubContext.Clients.Group(GroupName).SendAsync("To Group Users", Message);
        //    return Ok("Web Socket Send Successful.");
        //}
    }
}
