using Day01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.DAL
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<PriceOffer> PriceOffers { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BooksAuthors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies()
                .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information)
                .UseSqlServer("Data Source=.;Initial Catalog=BookStore;Integrated Security=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(b =>
            {
                b.HasData(
                    new Book() { BookId = 1, Title = "C++", Description = "C++ As Should Be!", PublishedOn = System.DateOnly.Parse("2025-08-10"), Publisher = "Eslam Elsaadany", Price = 150, ImageUrl = "any.com" },
                    new Book() { BookId = 2, Title = "C#", Description = "C# In Practice!", PublishedOn = System.DateOnly.Parse("2025-08-20"), Publisher = "Ahmed Khalid", Price = 190, ImageUrl = "any.com" },
                    new Book() { BookId = 3, Title = "Java", Description = "Java Java Java!", PublishedOn = System.DateOnly.Parse("2025-09-18"), Publisher = "Heba Ashraf", Price = 200, ImageUrl = "any.com" },
                    new Book() { BookId = 4, Title = "Python", Description = "Python Crazy Lang!", PublishedOn = System.DateOnly.Parse("2025-07-07"), Publisher = "Hady Abdo", Price = 720, ImageUrl = "any.com" },
                    new Book() { BookId = 5, Title = "Ruby", Description = "It's Not Singer Ruby!", PublishedOn = System.DateOnly.Parse("2025-08-10"), Publisher = "Eslam Elsaadany", Price = 170, ImageUrl = "any.com" },
                    new Book() { BookId = 6, Title = "R", Description = "R Is Modern Lang!", PublishedOn = System.DateOnly.Parse("2025-07-20"), Publisher = "Khalid Ahmed", Price = 390, ImageUrl = "any.com" },
                    new Book() { BookId = 7, Title = "HTML", Description = "HTML Is Not Language!", PublishedOn = System.DateOnly.Parse("2025-10-09"), Publisher = "Mona Zakarya", Price = 400, ImageUrl = "any.com" },
                    new Book() { BookId = 8, Title = "JS", Description = "JS Is More Crazy Than Python!", PublishedOn = System.DateOnly.Parse("2025-09-10"), Publisher = "Crazy Man", Price = 350, ImageUrl = "any.com" }
                    );
            });
            modelBuilder.Entity<PriceOffer>(p =>
            {
                p.Property(p => p.PromotionalText).HasMaxLength(50);
                p.Property(p => p.NewPrice).HasMaxLength(1000);
            });
            modelBuilder.Entity<BookAuthor>(ba =>
            {
                ba.HasKey(ba => new { ba.BookId, ba.AuthorId });
            });
        }
    }
}
