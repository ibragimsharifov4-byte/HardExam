using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Domain.Filters;

namespace Infrastructure.Repositories;

public class EmployeeRepository(AppDbContext appDbContext) : IEmployeeRepository
{
    private AppDbContext _context = appDbContext;

    public async Task<bool> AddEmployee(Employee employee)
    {
        _context.Employees.Add(employee);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
        if (employee == null)
            return false;

        _context.Employees.Remove(employee);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Employee?> GetEmployeeById(int id)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
        return employee;
    }

    public async Task<(List<Employee> Items, int TotalRecords)> GetEmployees(EmployeeFilter? filter)
    {
        filter ??= new EmployeeFilter();

        var employees = _context.Employees.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FirstName))
        {
            employees = employees.Where(x => x.FirstName.ToLower().Contains(filter.FirstName.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.LastName))
        {
            employees = employees.Where(x => x.LastName.ToLower().Contains(filter.LastName.ToLower()));
        }

        if (filter.Salary.HasValue)
        {
            employees = employees.Where(x => x.Salary == filter.Salary.Value);
        }

        if (filter.PositionId.HasValue)
        {
            employees = employees.Where(x => x.PositionId == filter.PositionId.Value);
        }

        if (filter.DepartmentId.HasValue)
        {
            employees = employees.Where(x => x.DepartmentId == filter.DepartmentId.Value);
        }

        if (filter.IsActive.HasValue)
        {
            employees = employees.Where(x => x.IsActive == filter.IsActive.Value);
        }

        var totalRecords = await employees.CountAsync();

        var items = await employees
            .OrderBy(x => x.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalRecords);
    }

    public async Task<bool> UpdateEmployee(Employee employee)
    {
        var existing = await _context.Employees.FirstOrDefaultAsync(x => x.Id == employee.Id);
        if (existing == null)
            return false;

        existing.FirstName = employee.FirstName;
        existing.LastName = employee.LastName;
        existing.Email = employee.Email;
        existing.Phone = employee.Phone;
        existing.HireDate = employee.HireDate;
        existing.Salary = employee.Salary;
        existing.DepartmentId = employee.DepartmentId;
        existing.PositionId = employee.PositionId;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<Employee>> GetEmployeesByFilter()
    {
        var res = await (from employee in _context.Employees
                         join position in _context.Positions on employee.PositionId equals position.Id
                         join department in _context.Departments on employee.DepartmentId equals department.Id
                         orderby employee.FirstName
                         select employee).ToListAsync();
        return res;
    }

    public async Task<bool> PatchEmployee(Employee employee)
    {
        var existing = await _context.Employees.FirstOrDefaultAsync(x => x.Id == employee.Id);
        if (existing == null)
            return false;

        existing.IsActive = false;
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}
