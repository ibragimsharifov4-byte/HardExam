using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class LeaveRequestRepository(AppDbContext appDbContext) : ILeaveReguestRepository
{
    private AppDbContext _context = appDbContext;

    public async Task<bool> AddLeaveRequest(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Add(leaveRequest);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<(List<LeaveRequest> Items, int TotalRecords)> GetLeaveRequests(LeaveRequestFilter? filter)
    {
        filter ??= new LeaveRequestFilter();
        var requests = _context.LeaveRequests
            .AsNoTracking()
            .AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            requests = requests.Where(x => x.EmployeeId == filter.EmployeeId);
        }

        if (filter.LeaveType.HasValue)
        {
            requests = requests.Where(x => x.LeaveType == filter.LeaveType);
        }

        if (filter.StartDate.HasValue)
        {
            requests = requests.Where(x => x.StartDate >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            requests = requests.Where(x => x.EndDate <= filter.EndDate);
        }

        if (filter.Status.HasValue)
        {
            requests = requests.Where(x => x.Status == filter.Status);
        }

        if (!string.IsNullOrWhiteSpace(filter.Reason))
        {
            requests = requests.Where(x =>
                x.Reason != null &&
                x.Reason.ToLower().Contains(filter.Reason.ToLower()));
        }

        if (filter.CreatedAt.HasValue)
        {
            requests = requests.Where(x =>
                x.CreatedAt.Date == filter.CreatedAt.Value.Date);
        }

        var totalRecords = await requests.CountAsync();
        var items = await requests
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, totalRecords);
    }

    public async Task<bool> ChangeStatus(int id, LeaveRequest leaveRequest)
    {
        var existing = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (existing == null)
            return false;

        existing.Status = leaveRequest.Status;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
