using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KRORD.Models
{
    public class Person
    {
        public int Id { get; set; }

        public string LastName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }

        public DateTime BirthDate { get; set; }
        public string? Notes { get; set; }

        public ICollection<CasePerson> CasePersons { get; set; } = new List<CasePerson>();
    }

}
