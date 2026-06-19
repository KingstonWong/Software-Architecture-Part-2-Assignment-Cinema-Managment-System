namespace Cinema_Assignment.Model
{
    public class Conversation
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }

        public string Message { get; set; }
        public string MessageType { get; set; }
        public DateTime SentTime { get; set; }
    }
}
