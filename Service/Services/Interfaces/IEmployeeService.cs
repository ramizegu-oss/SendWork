using Domain.Entities;
using Service.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(EmployeeCreateDto item);
        Task EditAsync(int id, EmployeeCreateDto item);
        Task<EmployeeDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<List<EmployeeDto>> GetAllAsync();
        Task<Employee> GetByIdForUpdate(int id);

        Task<List<EmployeeDto>> GetByAgeAsync(int age);
        Task<List<EmployeeDto>> GetByDepartmentIdAsync(int departmentId);
        Task<List<EmployeeDto>> SearchByDepartmentNameAsync(string departmentName);
        Task<List<EmployeeDto>> SearchByNameOrSurnameAsync(string keyword);
        Task<int> GetCountAsync();

    }
}
