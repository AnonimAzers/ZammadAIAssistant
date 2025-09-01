namespace Application.Dtos.Group
{
    public class GroupDto
    {
        public bool Active { get; init; }
        public object? AssignmentTimeout { get; init; }
        public DateTime CreatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public int CreatedById { get; init; }
        public object? EmailAddressId { get; init; }
        public bool FollowUpAssignment { get; init; }
        public string? FollowUpPossible { get; init; }
        public int Id { get; init; }
        public string? Name { get; init; }
        public string? NameLast { get; init; }
        public string? Note { get; init; }
        public object? ParentId { get; init; }
        public object? ReopenTimeInDays { get; init; }
        public bool SharedDrafts { get; init; }
        public string? Signature { get; init; }
        public int SignatureId { get; init; }
        public DateTime UpdatedAt { get; init; }
        public string? UpdatedBy { get; init; }
        public int UpdatedById { get; init; }
        public List<int> UserIds { get; init; } = new();
        public List<string> Users { get; init; } = new();
    }
}
