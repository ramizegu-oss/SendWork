using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.DTOs.Employee;
using Service.Exeptions;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepositoty _empRepo;
        private readonly IDepartmentRepository _departRepo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepositoty repo, IDepartmentRepository departRepo,IMapper mapper)
        {
            _empRepo = repo;
            _departRepo = departRepo;
            _mapper = mapper;
        }
        public async Task CreateAsync(EmployeeCreateDto item)
        {
            var departament = await _departRepo.GetByIdAsync(item.DepartmentId);
            var currentEmployee = await _empRepo.SearchAsync(d=> d.DepartmentId == item.DepartmentId);
            if (currentEmployee.Count() >= departament.Capacity)
            {
                throw new MaxCountExeption("This department has no available spots");
            }
            var mappedEmp = _mapper.Map<Employee>(item);
            await _empRepo.CreateAsync(mappedEmp);
        }

        public async Task DeleteAsync(int id)
        {
            var emp = await _empRepo.GetByIdAsync(id);
            if (emp is null)
            {
                throw new DataNotFoundException("Data Not Found!");
            }
           await _empRepo.DeleteAsync(emp);
        }

        public async Task EditAsync(int id, EmployeeCreateDto item)
        {
            var res = await _empRepo.GetByIdAsync(id);
            if (res is null)
            {
                throw new DataNotFoundException("Data Not Found!");
            }
            

            var departament = await _departRepo.GetByIdAsync(item.DepartmentId);
            var currentEmployee = await _empRepo.SearchAsync(d => d.DepartmentId == item.DepartmentId && d.Id != id);
            if (currentEmployee.Count() >= departament.Capacity)
            {
                throw new MaxCountExeption("This department has no available spots");
            }
            var update = _mapper.Map(item, res);
            await _empRepo.UpdateAsync(update);
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var res = await _empRepo.GetAllAsync();
            if (!res.Any())
            {
                throw new DataNotFoundException("Data Not Found!");
            }
            var emps = _mapper.Map<List<EmployeeDto>>(res);
            return emps;
        }

        public async Task<List<EmployeeDto>> GetByAgeAsync(int age)
        {
            var res = await _empRepo.SearchAsync(e=> e.Age == age);
            var emps = _mapper.Map<List<EmployeeDto>>(res);
            return emps;
        }

        public async Task<List<EmployeeDto>> GetByDepartmentIdAsync(int departmentId)
        {
            var res = await _empRepo.SearchAsync(e=> e.DepartmentId == departmentId);
            var emps = _mapper.Map<List<EmployeeDto>>(res);
            return emps;
        }

        public async Task<List<EmployeeDto>> SearchByDepartmentNameAsync(string departmentName)
        {
            var res = await _empRepo.SearchAsync(e => e.Department.Name.Trim().ToLower().Contains(departmentName.Trim().ToLower()));
            var emps = _mapper.Map<List<EmployeeDto>>(res);
            return emps;
        }

        public async Task<EmployeeDto> GetByIdAsync(int id)
        {
            var res = await _empRepo.GetByIdAsync(id);
            if (res is null)
            {
                throw new DataNotFoundException("Data Not Found!");
            }
            var emps = _mapper.Map<EmployeeDto>(res);
            return emps;
        }

        public async Task<int> GetCountAsync()
        {
            return await _empRepo.CountOfEmployeeAsync();
        }

        public async Task<List<EmployeeDto>> SearchByNameOrSurnameAsync(string keyword)
        {
            var res = await _empRepo.SearchAsync(e => e.Name.Trim().ToLower().Contains(keyword.Trim().ToLower()) || e.Surname.Trim().ToLower().Contains(keyword.Trim().ToLower()));
            var emps = _mapper.Map<List<EmployeeDto>>(res);
            return emps;
        }

        public async Task<Employee> GetByIdForUpdate(int id)
        {
            return await _empRepo.GetByIdAsync(id);
        }
    }
}
