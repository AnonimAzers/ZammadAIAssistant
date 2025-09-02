namespace Domain.Models
{
    public class Article
    {
        public int Id { get; private set; }
        public int TicketId { get; private set; }
        public string Subject { get; private set; }
        public string Body { get; private set; }
        public string? ContentType { get; init; }
        public string Type { get; init; }
        public bool Internal { get; private set; }
    }
}
