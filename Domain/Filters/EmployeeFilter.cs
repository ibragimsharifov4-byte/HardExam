using Domain.Models;

namespace Domain.Filters;

public class EmployeeFilter
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public decimal? Salary { get; set; }
    public bool? IsActive { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}