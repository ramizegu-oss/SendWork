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
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await Context.Departments.Include(d=> d.Employees).ToListAsync();
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            var res = await Context.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d=> d.Id == id);
            return res;
        }

        public async Task<List<Department>> SortByCapacityAsync(string key)
        {
            if (key is "asc")
            {
                return await Context.Departments.OrderBy(d=> d.Capacity).ToListAsync();
            }
            return await Context.Departments.OrderByDescending(d => d.Capacity).ToListAsync();

        }
    }
}
