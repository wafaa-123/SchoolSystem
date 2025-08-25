using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSystem.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public string Address { get; set; } = string.Empty;
        public decimal HourRate { get; set; }

        // Foreign Key
        public int Dept_ID { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<Course_Inst> Course_Insts { get; set; } = new List<Course_Inst>();
    }

}
