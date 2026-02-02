using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class EmployeeCase
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int CaseId { get; set; }
        public Case Case { get; set; } = null!;
    }

}
