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
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext Context;
        public BaseRepository(AppDbContext dbContext)
        {
            Context = dbContext;
        }
        public async Task CreateAsync(T item)
        {
            await Context.Set<T>().AddAsync(item);
            await Context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T item)
        {
            Context.Set<T>().Remove(item);
            await Context.SaveChangesAsync();
            
        }




        public async Task<List<T>> SearchAsync(Func<T, bool> predicate)
        {
            var items = await Context.Set<T>().ToListAsync();
            return items.Where(predicate).ToList();
        }

        public async Task UpdateAsync(T item)
        {
            Context.Set<T>().Update(item);
            await Context.SaveChangesAsync();
        }
    }
}
