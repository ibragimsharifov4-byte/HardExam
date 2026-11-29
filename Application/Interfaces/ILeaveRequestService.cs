using Application.Responses;
using Application.DTOs;
using Domain.Filters;

namespace Application.Interfaces;

public interface ILeaveRequestService
{
    Task<PageResponse<List<GetLeaveRequestDto>>> GetLeaveRequests(LeaveRequestFilter filter);
    Task<ApiResponse<bool>> AddLeaveRequest(CreateLeaveRequestDto leaveRequestDto);
    Task<ApiResponse<bool>> ApproveLeaveRequest(int id);
    Task<ApiResponse<bool>> RejectLeaveRequest(int id);
}
