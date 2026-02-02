using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class AccessLog
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public DateTime AccessTime { get; set; }
        public string Action { get; set; } = null!;
    }

}
