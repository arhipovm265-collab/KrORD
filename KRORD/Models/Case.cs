using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class Case
    {
        public int Id { get; set; }

        public string CaseNumber { get; set; } = null!;
        public string Title { get; set; } = null!;
        public DateTime StartDate { get; set; }

        public int StatusId { get; set; }
        public CaseStatus Status { get; set; } = null!;

        public ICollection<EmployeeCase> EmployeeCases { get; set; } = new List<EmployeeCase>();
        public ICollection<CasePerson> CasePersons { get; set; } = new List<CasePerson>();
        public ICollection<Operation> Operations { get; set; } = new List<Operation>();
    }

}
