using Application.Responses;
using Application.DTOs;
using Domain.Filters;

namespace Application.Interfaces;

public interface IEmployeeService
{
    Task<PageResponse<List<GetEmployeeDto>>> GetEmployees(EmployeeFilter filter);
    Task<ApiResponse<GetEmployeeByIdDto>> GetEmployeeById(int id);
    Task<ApiResponse<bool>> AddEmployee(CreateEmployeeDto employeeDto);
    Task<ApiResponse<bool>> UpdateEmployee(int id, UpdateEmployeeDto employeeDto);
    Task<ApiResponse<bool>> DeleteEmployee(int id);
    Task<ApiResponse<List<GetEmployeeDto>>> GetEmployeesByFilter();
    Task<ApiResponse<bool>> PatchEmployee(UpdateEmployeeDto employeeDto);
}
