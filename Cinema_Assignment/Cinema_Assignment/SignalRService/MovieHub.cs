using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

public class MovieHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"✅ User connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"🔴 User disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }

    // When a user joins a specific movie hall group
    public async Task JoinMovieHall(string movieScheduleCompanyId, string userName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, movieScheduleCompanyId);
        Console.WriteLine($"🎟️ {userName} joined hall: {movieScheduleCompanyId}");

        await Clients.Group(movieScheduleCompanyId)
            .SendAsync("UserConnected", userName);

        // ✅ Notify all users in the same hall except the one who joined
        await Clients.OthersInGroup(movieScheduleCompanyId).SendAsync("UserConnected", userName);
    }

    public async Task LeaveMovieHall(string movieScheduleCompanyId, string userName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, movieScheduleCompanyId);
        Console.WriteLine($"🚪 {userName} left hall: {movieScheduleCompanyId}");

        await Clients.Group(movieScheduleCompanyId)
            .SendAsync("UserDisconnected", userName);

        // ✅ Notify all users in the same hall except the one who joined
        await Clients.OthersInGroup(movieScheduleCompanyId).SendAsync("UserDisconnected", userName);
    }

    public async Task UpdateSeatStatus(string movieScheduleCompanyId, string seatId, bool isSelected, string userName)
    {
        Console.WriteLine($"🎥 {userName} {(isSelected ? "selected" : "unselected")} seat {seatId}");

        // Send update to everyone *including* the sender
        await Clients.Group(movieScheduleCompanyId)
            .SendAsync("ReceiveSeatStatus", seatId, isSelected, userName);
    }
}
