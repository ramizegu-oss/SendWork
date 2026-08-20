using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class EmployeeRepository : BaseRepository<Employee>, IEmployeeRepositoty
    {
        public EmployeeRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<int> CountOfEmployeeAsync()
        {
            return await Context.Employees.CountAsync();
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await Context.Employees.Include(d=> d.Department).ToListAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var res = await Context.Employees.Include(d=> d.Department).FirstOrDefaultAsync(e=> e.Id == id);
            return res;
        }
    }
}
