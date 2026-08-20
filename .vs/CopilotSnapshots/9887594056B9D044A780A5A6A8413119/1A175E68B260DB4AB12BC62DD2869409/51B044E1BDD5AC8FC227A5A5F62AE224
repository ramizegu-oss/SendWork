using AutoMapper;
using Domain.Entities;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.DTOs.Department;
using Service.Exeptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;
        private readonly IMapper _mapper;
        public DepartmentService(IDepartmentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;

        }
        public async Task CreateAsync(DepartmentCreateDto item)
        {
            var res = _mapper.Map<Department>(item);
            await _repo.CreateAsync(res);
        }

        public async Task DeleteAsync(int id)
        {
            var res = await _repo.GetByIdAsync(id);
            if (res is null)
            {
                throw new DataNotFoundException("Data Not Found!");
            }
            await _repo.DeleteAsync(res);
        }

        public async Task UpdateAsync(int id, DepartmentCreateDto item)
        {
            var res = await _repo.GetByIdAsync(id);
            if (res is null)
            {
                throw new DataNotFoundException("Data Not Found!");
            }
            var update = _mapper.Map(item,res);
            await _repo.UpdateAsync(update);
        }

        public async Task<List<DepartmentDto>> GetAllAsync()
        {
            return _mapper.Map<List<DepartmentDto>>(await _repo.GetAllAsync());
        }

        public async Task<DepartmentDto> GetByIdAsync(int id)
        {
            return _mapper.Map<DepartmentDto>(await _repo.GetByIdAsync(id));
        }

        public async Task<List<DepartmentDto>> SearchByName(string txt)
        {
            return _mapper.Map<List<DepartmentDto>>(await _repo.SearchAsync(d=> d.Name.Trim().ToLower().Contains(txt.Trim().ToLower())));
        }

        public async Task<List<DepartmentDto>> SortByCapacityAsync(string key)
        {
            var res = _mapper.Map<List<DepartmentDto>>(await _repo.SortByCapacityAsync(key));
            return res;
        }

        public async Task<Department> GetByIdForUpdate(int id)
        {
            return await _repo.GetByIdAsync(id);
        }
    }
}
