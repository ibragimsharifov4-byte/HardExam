using Application.Interfaces;
using Application.Responses;
using Application.DTOs;
using Domain.Enums;
using Domain.Models;
using Infrastructure.Interfaces;
using System.Net;
using Domain.Filters;

namespace Application.Services;

public class LeaveRequestService(ILeaveReguestRepository leaveRequestRepository, IEmployeeRepository employeeRepository) : ILeaveRequestService
{
    private ILeaveReguestRepository _leaveRequestRepository = leaveRequestRepository;
    private IEmployeeRepository _employeeRepository = employeeRepository;

    public async Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequestDto)
    {
        var leaveRequest = new LeaveRequest
        {
            EmployeeId = leaveRequestDto.EmployeeId,
            LeaveType = leaveRequestDto.LeaveType,
            StartDate = leaveRequestDto.StartDate,
            EndDate = leaveRequestDto.EndDate,
            Reason = leaveRequestDto.Reason,
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow,
        };

        var res = await _leaveRequestRepository.AddLeaveRequest(leaveRequest);
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Leave request added successfully", true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Failed to add leave request", false);
    }

    public async Task<PageResponse<List<GetLeaveRequestDto>>> GetLeaveRequests(LeaveRequestFilter filter)
    {
        filter.PageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 100 ? 100 : filter.PageSize;

        var (items, totalRecords) = await _leaveRequestRepository.GetLeaveRequests(filter);

        var (employees, _) = await _employeeRepository.GetEmployees(new EmployeeFilter
        {
            PageNumber = 1,
            PageSize = int.MaxValue
        });
        var employeeNames = employees.ToDictionary(e => e.Id, e => $"{e.FirstName} {e.LastName}");
        var leaveRequests = new List<GetLeaveRequestDto>();
        foreach (var leaveRequest in items)
        {
            leaveRequests.Add(new GetLeaveRequestDto
            {
                Id = leaveRequest.Id,
                EmployeeId = leaveRequest.EmployeeId,
                EmployeeName = employeeNames.GetValueOrDefault(leaveRequest.EmployeeId, ""),
                LeaveType = leaveRequest.LeaveType,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                Status = leaveRequest.Status,
                Reason = leaveRequest.Reason,
                CreatedAt = leaveRequest.CreatedAt
            });
        }
        return new PageResponse<List<GetLeaveRequestDto>>
        {
            StatusCode = HttpStatusCode.OK,
            Message = "Leave requests retrieved successfully",
            Data = leaveRequests,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling((double)totalRecords / filter.PageSize)
        };
    }

    public async Task<ApiResponse<bool>> ApproveLeaveRequest(int id)
    {
        var res = await _leaveRequestRepository.ChangeStatus(id, new LeaveRequest { Status = LeaveStatus.Approved });
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Leave request approved", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Leave request not found", false);
    }

    public async Task<ApiResponse<bool>> RejectLeaveRequest(int id)
    {
        var res = await _leaveRequestRepository.ChangeStatus(id, new LeaveRequest { Status = LeaveStatus.Rejected });
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Leave request rejected", true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound, "Leave request not found", false);
    }
}
