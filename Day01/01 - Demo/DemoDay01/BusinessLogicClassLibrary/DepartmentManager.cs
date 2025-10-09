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
    public static class DepartmentManager
    {
        public static void GetAllDepartments()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var departments = dbContext.Departments.ToList();
                foreach (var dept in departments)
                {
                    Console.WriteLine(dept);
                }
            }
        }
        public static void GetDepartment(int deptNo)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var dept = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);
                if (dept is not null)
                    Console.WriteLine(dept);
                else
                    Console.WriteLine("Not Founded!");
            }
        }
        public static void AddDept(Department dept)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                dbContext.Departments.Add(dept);
                dbContext.SaveChanges();
            }
        }
        public static void GetDepartmentAndAddStudent(int deptNo, Student std)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                try
                {
                    Department? department = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);
                    Console.WriteLine(department);
                    department?.Students.Add(std);
                    dbContext.SaveChanges();
                    foreach (var item in dbContext.Students)
                    {
                        Console.WriteLine(item);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex.Message}"); ;
                }
            }
        }
        public static void GetDeptsName()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Departments.GroupBy(d => d.DeptName).Select(g => new { g.Key, Students = g.SelectMany(g => g.Students) }).ToList();
                foreach (var item in res)
                {
                    Console.WriteLine($"Department ({item.Key}): ");
                    if (item.Students.Count() <= 0)
                        Console.WriteLine("  No Students In This Department!");
                    else
                        foreach (var std in item.Students)
                        {
                            Console.WriteLine($"  {std}");
                        }
                }
            }
        }
        public static void GetDeptsNameWithSecondChar_a()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Departments.Where(d => EF.Functions.Like(d.DeptName, "_a%")).Select(d => new { Name = d.DeptName }).ToList();
                Console.WriteLine("Departments With Second Char In Name = a :");
                foreach (var item in res)
                {
                    Console.WriteLine(item);
                }
            }
        }
        public static void UpdateNameOfDepartment(int deptNo, string name)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var department = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);

                if (department is not null)
                {
                    department.DeptName = name;
                    dbContext.SaveChanges();
                    Console.WriteLine("Updated In DB!");
                }
                else
                    Console.WriteLine("Not Founded!");
            }
        }
        public static void DeleteDepartment(int deptNo)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var department = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);

                if (department is not null)
                {
                    dbContext.Departments.Remove(department);
                    dbContext.SaveChanges();
                    Console.WriteLine("Deleted From DB!");
                }
                else
                    Console.WriteLine("Not Founded!");
            }
        }
    }
}
