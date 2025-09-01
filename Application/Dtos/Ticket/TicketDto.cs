using Application.Dtos.Group;
using Application.Dtos.Priority;
using Application.Dtos.User;

namespace Application.Dtos.Ticket
{
    public class TicketDto
    {
        public int ArticleCount { get; init; }
        public List<int> ArticleIds { get; init; } = new();
        public object? ChecklistId { get; init; } // Может быть null, тип неизвестен
        public DateTime? CloseAt { get; init; }
        public int? CloseDiffInMin { get; init; }
        public DateTime? CloseEscalationAt { get; init; }
        public int? CloseInMin { get; init; }
        public string? CreateArticleSender { get; init; }
        public int CreateArticleSenderId { get; init; }
        public string? CreateArticleType { get; init; }
        public int CreateArticleTypeId { get; init; }
        public DateTime CreatedAt { get; init; }
        public UserDto? CreatedBy { get; init; }
        public int CreatedById { get; init; }
        public CustomerDto? Customer { get; init; }
        public int CustomerId { get; init; }
        public DateTime? EscalationAt { get; init; }
        public DateTime? FirstResponseAt { get; init; }
        public int? FirstResponseDiffInMin { get; init; }
        public DateTime? FirstResponseEscalationAt { get; init; }
        public int? FirstResponseInMin { get; init; }
        public GroupDto? Group { get; init; }
        public int GroupId { get; init; }
        public int Id { get; init; }
        public DateTime? LastCloseAt { get; init; }
        public DateTime? LastContactAgentAt { get; init; }
        public DateTime? LastContactAt { get; init; }
        public DateTime? LastContactCustomerAt { get; init; }
        public DateTime? LastOwnerUpdateAt { get; init; }
        public string? Note { get; init; }
        public string? Number { get; init; }
        public object? OrganizationId { get; init; } // Может быть null, тип неизвестен
        public Dictionary<string, object> Organization { get; init; } = new();
        public UserDto? Owner { get; init; }
        public int OwnerId { get; init; }
        public DateTime? PendingTime { get; init; }
        public Dictionary<string, object> Preferences { get; init; } = new();
        public PriorityDto? Priority { get; init; }
        public int PriorityId { get; init; }
        public List<int> ReferencingChecklistIds { get; init; } = new();
        public List<object> ReferencingChecklists { get; init; } = new(); // Пустые массивы
        public string? State { get; init; }
        public int StateId { get; init; }
        public List<object> TicketTimeAccounting { get; init; } = new();
        public List<int> TicketTimeAccountingIds { get; init; } = new();
        public object? TimeUnit { get; init; } // Может быть null
        public string? Title { get; init; }
        public string? Type { get; init; }
        public int? UpdateDiffInMin { get; init; }
        public DateTime? UpdateEscalationAt { get; init; }
        public int? UpdateInMin { get; init; }
        public DateTime UpdatedAt { get; init; }
        public UserDto? UpdatedBy { get; init; }
        public int UpdatedById { get; init; }
    }
}
