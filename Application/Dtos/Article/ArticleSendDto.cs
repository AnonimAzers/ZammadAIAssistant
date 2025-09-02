namespace Application.Dtos.Article
{
    public class ArticleSendDto
    {
        public int TicketId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string ContentType { get; set; }
        public string Type { get; set; }
        public bool Internal { get; set; }
        public string Sender { get; set; }
        public string? Recipient { get; set; }

    }
}
