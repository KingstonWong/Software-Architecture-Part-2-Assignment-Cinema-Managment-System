namespace Cinema_Assignment.SignalRService
{
    public interface IChatClient
    {
        Task ReceiveMessage(string senderId, string message, DateTime sentTime);
        Task UserConnected(string userId);
        Task UserDisconnected(string userId);
    }
}
