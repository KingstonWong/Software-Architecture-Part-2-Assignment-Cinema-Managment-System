using Cinema_Assignment.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace Cinema_Assignment.SignalRService
{
    [Authorize]
    public sealed class ChatHub : Hub<IChatClient>
    {
        // store connected users (userId, userName)
        private static ConcurrentDictionary<string, string> _activeUsers = new();

        // This safely exposes the connected users without allowing outside classes to modify them.
        public static IReadOnlyDictionary<string, string> ActiveUsers => _activeUsers;

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst("userId")?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                _activeUsers[userId] = Context.ConnectionId;
                await Clients.All.UserConnected(userId);
                Console.WriteLine($"🟢 Connected: {userId} ({Context.ConnectionId})");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = _activeUsers.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!string.IsNullOrEmpty(user.Key))
            {
                _activeUsers.TryRemove(user.Key, out _);
                await Clients.All.UserDisconnected(user.Key);
                Console.WriteLine($"🔴 Disconnected: {user.Key}");
            }

            await base.OnDisconnectedAsync(exception);
        }

        // Send a message to specific receiver
        public async Task SendMessage(string senderId, string receiverId, string message, DateTime sentTime)
        {
            if (_activeUsers.TryGetValue(receiverId, out var recvConnId))
                await Clients.Client(recvConnId).ReceiveMessage(senderId, message, sentTime);

            if (_activeUsers.TryGetValue(senderId, out var senderConnId))
                await Clients.Client(senderConnId).ReceiveMessage(senderId, message, sentTime);

            Console.WriteLine($"💬 {senderId} → {receiverId}: {message}");
        }

        public static List<object> GetActiveUsers()
        {
            return _activeUsers.Select(u => new { userId = u.Key }).ToList<object>();
        }
    }
}
