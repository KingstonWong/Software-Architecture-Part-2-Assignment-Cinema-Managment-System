using Microsoft.AspNetCore.SignalR;

namespace Cinema_Assignment.SignalRService
{
    public class SignalHub : Hub
    {
        //public override async Task OnConnectedAsync()
        //{
        //    await Clients.All.SendAsync("ReceiveMessage", $"ConnectionID = ({ Context.ConnectionId}) has joined.");
        //}
    }
}
