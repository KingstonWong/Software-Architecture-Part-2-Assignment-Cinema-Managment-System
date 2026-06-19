namespace Cinema_Assignment.Model
{
    public class ConnectedUser
    {
        public string UserName { get; set; }
        public string ConnectionId { get; set; }
        public DateTime ConnectTime { get; set; }
        public string Group { get; set; }
    }

    public static class Database
    {
        public static List<ConnectedUser> ConnectedUsers = new List<ConnectedUser>();
    }
}
