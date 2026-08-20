using Domain.Entities;
using Service.DTOs.Department;
using Service.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task CreateAsync(DepartmentCreateDto item);
        Task UpdateAsync(int id, DepartmentCreateDto item);
        Task<DepartmentDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<List<DepartmentDto>> GetAllAsync();
        Task<Department> GetByIdForUpdate(int id);


        Task<List<DepartmentDto>> SearchByName(string txt);
        Task<List<DepartmentDto>> SortByCapacityAsync(string key); 
    }
}
