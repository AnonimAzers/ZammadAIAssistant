namespace Application.Dtos.Priority
{
    public class PriorityDto
    {
        public bool Active { get; init; }
        public DateTime CreatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public int CreatedById { get; init; }
        public bool DefaultCreate { get; init; }
        public int Id { get; init; }
        public string? Name { get; init; }
        public string? Note { get; init; }
        public object? UiColor { get; init; }
        public object? UiIcon { get; init; }
        public DateTime UpdatedAt { get; init; }
        public string? UpdatedBy { get; init; }
        public int UpdatedById { get; init; }
    }
}
