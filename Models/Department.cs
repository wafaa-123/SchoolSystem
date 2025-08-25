using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSystem.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime HiringDate { get; set; }

        // رئيس القسم (Instructor واحد فقط)
        public int Ins_ID { get; set; }
        public Instructor Manager { get; set; } = null!;

        // كل قسم له أكثر من مدرس
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }

}
