using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee :  BaseEntity
    {
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required int Age { get; set; }
        public  string Adress { get; set; }
        public Department Department { get; set; }
        public required int DepartmentId { get; set; }
    }
}
