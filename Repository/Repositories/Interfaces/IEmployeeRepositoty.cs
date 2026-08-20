using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interfaces
{
    public interface IEmployeeRepositoty : IBaseRepository<Employee>
    {
        public Task<int> CountOfEmployeeAsync();
        public Task<List<Employee>> GetAllAsync();
        public Task<Employee> GetByIdAsync(int id);

    }
}
