using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class Operation
    {
        public int Id { get; set; }

        public int CaseId { get; set; }
        public Case Case { get; set; } = null!;

        public string OperationName { get; set; } = null!;
        public DateTime OperationDate { get; set; }
        public string? Result { get; set; }
    }

}
