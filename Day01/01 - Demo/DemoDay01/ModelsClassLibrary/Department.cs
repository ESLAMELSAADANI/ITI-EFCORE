using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelsClassLibrary
{
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]//Stop Identity for generate values for this column
        //[Key,DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DeptNo { get; set; }
        [MaxLength(50)]//To override the default nvarchar(max)
        public string? DeptName { get; set; }
        public int? Capacity { get; set; }
        public virtual HashSet<Student> Students { get; set; } = new HashSet<Student>();//Navigational Property Represent Relation 1-M between Student-Department
                                                                                //Relation Mapped as FK column in Student Table In DB called (DepartmentDeptNo).

        public virtual List<Course> Courses { get; set; } = new List<Course>();

        public override string ToString()
        {
            return $"{DeptNo} - {DeptName} - {Capacity}";
        }
    }
}
