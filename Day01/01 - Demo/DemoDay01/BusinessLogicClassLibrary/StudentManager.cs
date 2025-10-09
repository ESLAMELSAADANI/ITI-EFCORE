using DAL_ClassLibrary;
using Microsoft.EntityFrameworkCore;
using ModelsClassLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BusinessLogicClassLibrary
{
    public static class StudentManager
    {
        public static void GetAllStudents()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var students = dbContext.Students.ToList();
                if (students is null)
                    Console.WriteLine("There Are No Students!");
                else
                    foreach (var std in students)
                        Console.WriteLine(std);
            }
        }
        public static void GetStudent(int stId)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var student = dbContext.Students.SingleOrDefault(s => s.Id == stId);
                if (student is not null)
                    Console.WriteLine(student);
                else
                    Console.WriteLine("Not Founded!");
            }
        }
        public static void AddStudent(Student std)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                Console.WriteLine(dbContext.Entry(std).State);
                dbContext.Students.Add(std);
                Console.WriteLine(dbContext.Entry(std).State);
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(std).State);
            }
        }
        public static void UpdateStudentName(int stId, string name)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var student = dbContext.Students.SingleOrDefault(s => s.Id == stId);
                if (student is not null)
                {
                    student.Name = name;
                    dbContext.SaveChanges();
                    Console.WriteLine("Updated In DB!");
                }
                else
                    Console.WriteLine("Not Founded!");

            }
        }
        public static void DeleteStudent(int stId)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var student = dbContext.Students.SingleOrDefault(s => s.Id == stId);
                if (student is not null)
                {
                    dbContext.Students.Remove(student);
                    dbContext.SaveChanges();
                    Console.WriteLine("Deleted From DB!");
                }
                else
                {
                    Console.WriteLine("Not Founded!");
                }
            }
        }
        public static void GetStudentsDataAndDeptName()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Students.Select(s => new { s.Id, s.Name, DeptName = s.Department.DeptName });

                foreach (var item in res)
                {
                    Console.WriteLine(item);
                }

            }
        }
        public static void GetStudentsDataAndDeptData_ExplicitLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var students = dbContext.Students.ToList();

                foreach (var student in students)
                {
                    dbContext.Entry(student).Reference(s => s.Department).Load();//Load Data Of Navigational Property(Department) with each student object -> make query to DB with each object
                    Console.WriteLine($"{student.Name} - {student.Department.DeptName}");
                }

            }
        }
        public static void GetStudentsDataAndDeptData_EeagerLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var students = dbContext.Students.Include(s => s.Department).ToList();//Load Data Of Navigational Property (Department) For All students objects once with one query to DB (Inner Join).

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Name} - {student.Department.DeptName}");
                }
            }
        }
        public static void GetStudentsDataAndDeptData_LazyLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var students = dbContext.Students.ToList();//Departments Data Not Loaded Here

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Name} - {student.Department.DeptName}");//Department Data Of Every Object Loaded Here.
                }
            }
        }

    }
}
