using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interfaces
{
    public interface IDepartmentRepository : IBaseRepository<Department>
    {
        Task<List<Department>> SortByCapacityAsync(string key);
        Task<List<Department>> GetAllAsync();
        Task<Department> GetByIdAsync(int id);
    }
}
