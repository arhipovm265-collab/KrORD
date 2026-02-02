using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DepartmentName { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }

}
