using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string LastName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }

        public int RankId { get; set; }
        public Rank Rank { get; set; } = null!;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<EmployeeCase> EmployeeCases { get; set; } = new List<EmployeeCase>();
        public ICollection<AccessLog> AccessLogs { get; set; } = new List<AccessLog>();
    }

}
