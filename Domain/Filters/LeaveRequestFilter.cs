using Domain.Models;
using Domain.Enums;
namespace Domain.Filters;

public class LeaveRequestFilter
{
    public int? EmployeeId { get; set; }
    public LeaveType? LeaveType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public LeaveStatus? Status { get; set; }
    public string? Reason { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}