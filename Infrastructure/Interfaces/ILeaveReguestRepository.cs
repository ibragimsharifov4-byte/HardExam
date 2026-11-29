using Domain.Filters;
using Domain.Models;

namespace Infrastructure.Interfaces;

public interface ILeaveReguestRepository
{
    Task<(List<LeaveRequest> Items, int TotalRecords)> GetLeaveRequests(LeaveRequestFilter filter);
    Task<bool> AddLeaveRequest(LeaveRequest leaveRequest);
    Task<bool> ChangeStatus(int id , LeaveRequest leaveRequest);
}
