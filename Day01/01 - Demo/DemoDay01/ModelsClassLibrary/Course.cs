using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsClassLibrary
{
    public class Course
    {
        public int CrsId { get; set; }
        public string CrsName { get; set; }
        public int CrsHours { get; set; }
        //public int Xyz { get; set; }

        public virtual List<Department> Departments { get; set; } = new List<Department>();

        public virtual List<StudentCourse> CoursesStudent { get; set; } = new List<StudentCourse>();
    }
}
