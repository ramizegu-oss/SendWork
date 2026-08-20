using Domain.Entities;
using Service.DTOs.Department;
using Service.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Helpers.ExtentionMethods
{
    public static class PrintExtentionMenthod
    {
        public static void DepPrint(this DepartmentDto d)
        {
            Console.WriteLine($"Name: {d.Name} | Capacity: {d.Capacity} | Free Space: {d.FreeSpace} | Id: {d.Id}");
        }
        public static void EmpPrint(this EmployeeDto e)
        {
            Console.WriteLine($"Full Name: {e.FullName} | Age: {e.Age} | Address: {e.Adress} | Departament Name: {e.DepartmentName} | Id: {e.Id}");
        }
    }
}
