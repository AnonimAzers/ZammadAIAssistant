using Application.Dtos.User;

namespace Application.Dtos.Article
{
    public class ArticleDto
    {
        public List<object> Attachments { get; init; } = new();
        public string? Body { get; init; }
        public string? Cc { get; init; }
        public string? ContentType { get; init; }
        public DateTime CreatedAt { get; init; }
        public UserDto? CreatedBy { get; init; }
        public int CreatedById { get; init; }
        public string? DetectedLanguage { get; init; }
        public string? From { get; init; }
        public int Id { get; init; }
        public string? InReplyTo { get; init; }
        public bool Internal { get; init; }
        public string? MessageId { get; init; }
        public string? MessageIdMd5 { get; init; }
        public string? OriginBy { get; init; }
        public int OriginById { get; init; }
        public Dictionary<string, object> Preferences { get; init; } = new();
        public string? ReplyTo { get; init; }
        public string? Sender { get; init; }
        public int SenderId { get; init; }
        public string? Subject { get; init; }
        public int TicketId { get; init; }
        public object? TimeUnit { get; init; }
        public string? To { get; init; }
        public string? Type { get; init; }
        public int TypeId { get; init; }
        public DateTime UpdatedAt { get; init; }
        public UserDto? UpdatedBy { get; init; }
        public int UpdatedById { get; init; }
        public decimal AccountedTime { get; init; }
    }
}
