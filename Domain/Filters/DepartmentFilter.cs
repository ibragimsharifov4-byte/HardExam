namespace Domain.Filters;

public class DepartmentFilter
{
    public string? Name { get; set; } = null!;
    public string? Description { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
