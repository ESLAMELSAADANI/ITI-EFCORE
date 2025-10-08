using DemoDay01.DAL;
using DemoDay01.Models;
using Microsoft.EntityFrameworkCore;
namespace DemoDay01
{
    internal class Program
    {
        public static void GetAllData()
        {
            using ApplicationDbContext db = new ApplicationDbContext();
            var res = db.Departments.ToList();
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
        }

        public static void AddDept()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                Department department = new Department() { DeptNo = 600, DeptName = "Java", Capacity = 50 };
                Console.WriteLine(dbContext.Entry(department).State);//Detached
                dbContext.Departments.Add(department);
                Console.WriteLine(dbContext.Entry(department).State);//Added
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(department).State);//Unchanged
            }
        }

        public static void AddStudent()
        {
            Student std = new Student() { Name = "EslamElsaadany", Age = 20, Email = "e@e.e", DeptNo = 100 };
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                Console.WriteLine(dbContext.Entry(std).State);//Detached
                dbContext.Students.Add(std);
                Console.WriteLine(dbContext.Entry(std).State);//Added
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(std).State);//Unchanged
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
                var res = dbContext.Departments.Where(d => EF.Functions.Like(d.DeptName, "_a%")).Select(d => new {Name = d.DeptName}).ToList();
                Console.WriteLine("Departments With Second Char In Name = a :");
                foreach (var item in res)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public static void UpdateNameOfDepartment(int deptNo)
        {
            using(ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var department = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);
          
                Console.WriteLine(dbContext.Entry(department).State);//Unchanged
                if(department != null)
                    department.DeptName = "Cross Platform";
                Console.WriteLine(dbContext.Entry(department).State);//Modified
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(department).State);//Unchanged

                Console.WriteLine(dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo));
                
            }
        }

        public static void DeleteDepartment(int deptNo)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var department = dbContext.Departments.SingleOrDefault(d => d.DeptNo == deptNo);
                
                Console.WriteLine(dbContext.Entry(department).State);//Unchanged
                dbContext.Departments.Remove(department);
                Console.WriteLine(dbContext.Entry(department).State);//Deleted
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(department).State);//Detached
            }
        }

        public static void GetStudentsDataAndDeptName()
        {
            using(ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Students.Select(s => new { s.Id,s.Name, DeptName = s.Department.DeptName });

                foreach (var item in res)
                {
                    Console.WriteLine(item); 
                }
                
            }
        }

        public static void GetStudentsDataAndDeptData_ExplicitLoading()
        {
            using(ApplicationDbContext dbContext = new ApplicationDbContext())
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
            using(ApplicationDbContext dbContext = new ApplicationDbContext())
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
            using(ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var students = dbContext.Students.ToList();//Departments Data Not Loaded Here

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Name} - {student.Department.DeptName}");//Department Data Of Every Object Loaded Here.
                }
            }
        }

        static void Main(string[] args)
        {
            //GetAllData();
            //AddDept();
            //AddStudent();
            //GetDepartmentAndAddStudent(100, new Student() { Name = "Heba Elsaadany", Age = 21, Email = "H@H.HH" });
            //GetDeptsName();
            //GetDeptsNameWithSecondChar_a();
            //UpdateNameOfDepartment(100);
            //DeleteDepartment(700);
            //GetStudentsDataAndDeptName();
            //GetStudentsDataAndDeptData_ExplicitLoading();
            //GetStudentsDataAndDeptData_EeagerLoading();
            //GetStudentsDataAndDeptData_LazyLoading();
        }
    }
}
