using ModelsClassLibrary;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_ClassLibrary
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseLazyLoadingProxies()
                .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)
                .UseSqlServer("Data Source=.;Initial Catalog=TestEfCore;Integrated Security=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(d =>
            {
                d.HasData(
                    new Department() { DeptNo = 100, DeptName = ".NET", Capacity = 30 },
                    new Department() { DeptNo = 200, DeptName = ".OS", Capacity = 40 },
                    new Department() { DeptNo = 300, DeptName = "PD", Capacity = 35 },
                    new Department() { DeptNo = 400, DeptName = "AI", Capacity = 20 });
            });
            modelBuilder.Entity<Course>(c =>
            {
                c.HasKey(c => c.CrsId);
                //c.Property(c => c.CrsId).ValueGeneratedOnAdd();
                c.Property(c => c.CrsName).HasMaxLength(50).IsRequired().HasColumnName("CourseName");
                //c.Ignore(c => c.Xyz);//Not Mapped
            });
            //=== Configuration of 1-M RelationShip ===
            //modelBuilder.Entity<Student>().HasOne(s => s.Department)
            //                              .WithMany(d => d.Students)
            //                              .HasForeignKey(s => s.DeptNo)
            //                              .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentCourse>(sc =>
            {
                sc.HasKey(sc => new { sc.StudentId, sc.CrsId });//Composite Key
            });

        }

    }
}
