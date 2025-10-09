using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsClassLibrary
{
    public class Student//Represent table in DB
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Email { get; set; }

        [ForeignKey("Department")]
        public int DeptNo { get; set; }
        public virtual Department Department { get; set; }//Navigational Property

        public virtual List<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

        public override string ToString()
        {
            return $"{Id} - {Name} - {Age} - {Email} - {DeptNo}";
        }
    }
}
