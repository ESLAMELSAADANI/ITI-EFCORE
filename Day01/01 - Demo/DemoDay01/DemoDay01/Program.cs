using static BusinessLogicClassLibrary.StudentManager;
using static BusinessLogicClassLibrary.DepartmentManager;
using DAL_ClassLibrary;
using ModelsClassLibrary;
using Microsoft.EntityFrameworkCore;
using BusinessLogicClassLibrary;
using Microsoft.Identity.Client;

namespace DemoDay01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //====== Student Manager =========
            //GetAllStudents();
            //GetStudent(10);
            //GetStudentsDataAndDeptName();
            //GetStudentsDataAndDeptData_ExplicitLoading();
            //GetStudentsDataAndDeptData_EeagerLoading();
            //GetStudentsDataAndDeptData_LazyLoading();
            //AddStudent(new Student() { Name = "Sama Ashraf", Age = 19,Email = "Sama@s.s",DeptNo = 200});
            //UpdateStudentName(9, "NewName!");
            //DeleteStudent(9);
            //================================

            //====== Department Manager =========
            //GetAllDepartments();
            //GetDepartment(100);
            //GetDepartmentAndAddStudent(100, new Student() { Name = "Heba Elsaadany", Age = 21, Email = "H@H.HH" });
            //GetDeptsName();
            //GetDeptsNameWithSecondChar_a();
            //UpdateNameOfDepartment(200,"OS");
            //DeleteDepartment(600);
            //================================

        }
    }
}
