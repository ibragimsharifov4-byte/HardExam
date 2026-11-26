namespace Domain.Filters;

public class DepartmentFilter
{
    public string? Name { get; set; } = null!;
    public string? Description { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
}
