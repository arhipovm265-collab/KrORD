using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class CasePerson
    {
        public int CaseId { get; set; }
        public Case Case { get; set; } = null!;

        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;
    }

}
