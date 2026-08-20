using AutoMapper;
using Domain.Entities;
using Service.DTOs.Department;
using Service.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.AutoMapingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EmployeeCreateDto, Employee>();
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest=> dest.FullName,opt=> opt.MapFrom(src=> src.Name + " " + src.Surname))
                .ForMember(dest=> dest.DepartmentName,opt=> opt.MapFrom(src=> src.Department.Name));



            CreateMap<Department,DepartmentDto>().ForMember(dest=> dest.FreeSpace,opt=> opt.MapFrom(src=> src.Capacity - src.Employees.Count()));
            CreateMap<DepartmentCreateDto, Department>();
        }
    }
}
