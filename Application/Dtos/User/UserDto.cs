namespace Application.Dtos.User
{
    public class UserDto
    {
        public bool Active { get; init; }
        public string? Address { get; init; }
        public string? City { get; init; }
        public string? Country { get; init; }
        public DateTime CreatedAt { get; init; }
        public string? CreatedBy { get; init; }
        public int CreatedById { get; init; }
        public string? Department { get; init; }
        public string? Email { get; init; }
        public string? Fax { get; init; }
        public string? Firstname { get; init; }
        public int Id { get; init; }
        public object? Image { get; init; }
        public object? ImageSource { get; init; }
        public string? Lastname { get; init; }
        public string? Login { get; init; }
        public string? Mobile { get; init; }
        public string? Note { get; init; }
        public object? OrganizationId { get; init; }
        public List<int> OrganizationIds { get; init; } = new();
        public List<object> Organizations { get; init; } = new();
        public bool OutOfOffice { get; init; }
        public DateTime? OutOfOfficeEndAt { get; init; }
        public int? OutOfOfficeReplacementId { get; init; }
        public DateTime? OutOfOfficeStartAt { get; init; }
        public List<int> OverviewSortingIds { get; init; } = new();
        public List<object> OverviewSortings { get; init; } = new();
        public string? Phone { get; init; }
        public List<int> RoleIds { get; init; } = new();
        public List<string> Roles { get; init; } = new();
        public object? Source { get; init; }
        public string? Street { get; init; }
        public List<int> TwoFactorPreferenceIds { get; init; } = new();
        public List<object> TwoFactorPreferences { get; init; } = new();
        public DateTime UpdatedAt { get; init; }
        public string? UpdatedBy { get; init; }
        public int UpdatedById { get; init; }
        public bool Verified { get; init; }
        public bool Vip { get; init; }
        public string? Web { get; init; }
        public string? Zip { get; init; }
    }
}
