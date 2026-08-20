using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.DTOs.Employee
{
    public class EmployeeDto : BaseEntity
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string DepartmentName { get; set; }
        public string Adress { get; set; }
    }
}
