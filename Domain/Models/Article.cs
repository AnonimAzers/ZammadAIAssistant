namespace Domain.Models
{
    public class Article
    {
        public int Id { get; private set; }
        public int TicketId { get; private set; }
        public string From { get; private set; }
        public string To { get; private set; }
        public string Subject { get; private set; }
        public string Body { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool Internal { get; private set; }
    }
}
