using Application.Responses;
using Application.DTOs;
using Domain.Models;
using Domain.Filters;

namespace Application.Interfaces;

public interface IDepartmentService
{
    Task<PageResponse<List<GetDepartmentDto>>> GetDepartments(DepartmentFilter filter);
    Task<ApiResponse<GetDepartmentByIdDto>> GetDepartmentById(int id);
    Task<ApiResponse<bool>> AddDepartment(CreateDepartmentDto departmentDto);
    Task<ApiResponse<bool>> UpdateDepartment(int id, UpdateDepartmentDto departmentDto);
    Task<ApiResponse<bool>> DeleteDepartment(int id);
}
