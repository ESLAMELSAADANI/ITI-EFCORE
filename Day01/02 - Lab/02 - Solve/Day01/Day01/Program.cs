using Day01.DAL;
using Day01.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Day01
{
    internal class Program
    {
        public static void GetAllBooks()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var books = dbContext.Books.ToList();

                foreach (var book in books)
                {
                    Console.WriteLine(book);
                }
            }
        }

        public static void GetBook(int bookID)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var book = dbContext.Books.SingleOrDefault(b => b.BookId == bookID);
                Console.WriteLine(book);
            }
        }

        public static void AddBook(Book book)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                Console.WriteLine(dbContext.Entry(book).State);
                dbContext.Books.Add(book);
                Console.WriteLine(dbContext.Entry(book).State);
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(book).State);
            }
        }

        public static void GetBooksName()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Books.GroupBy(b => b.Title).Select(g => new { g.Key, Reviews = g.SelectMany(b => b.Reviews) });
                foreach (var item in res)
                {
                    Console.WriteLine($"Book ({item.Key}):");
                    if (item.Reviews.Count() <= 0)
                        Console.WriteLine("  No Reviews For This Book!");
                    foreach (var review in item.Reviews)
                    {
                        Console.WriteLine($"  - {review}");
                    }
                }
            }
        }

        public static void GetBooksPublisherWithThirdChar_a()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var res = dbContext.Books.Where(b => EF.Functions.Like(b.Publisher, "__a%"));
                foreach (var item in res)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public static void UpdateNameOfBook(int bookId)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var book = dbContext.Books.SingleOrDefault(b => b.BookId == bookId);
                Console.WriteLine(dbContext.Entry(book).State);
                if (book is not null)
                    book.Title = "New Title";
                Console.WriteLine(dbContext.Entry(book).State);
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(book).State);

            }
        }

        public static void DeleteBook(int bookId)
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var book = dbContext.Books.SingleOrDefault(b => b.BookId == bookId);
                Console.WriteLine(dbContext.Entry(book).State);
                if (book != null)
                    dbContext.Remove(book);
                Console.WriteLine(dbContext.Entry(book).State);
                dbContext.SaveChanges();
                Console.WriteLine(dbContext.Entry(book).State);
            }
        }

        public static void GetBooksDataAndReviews_ExplicitLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var books = dbContext.Books.ToList();

                foreach (var book in books)
                {
                    dbContext.Entry(book).Collection(b => b.Reviews).Load();
                    Console.WriteLine($"{book.Title}:");
                    if (book.Reviews.Count() <= 0)
                        Console.WriteLine("  No Reviews For This Book!");
                    foreach (var review in book.Reviews)
                    {
                        Console.WriteLine($"  - {review}");
                    }
                }
            }
        }

        public static void GetBooksDataAndReviews_EagerLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var books = dbContext.Books.Include(b => b.Reviews);

                foreach (var book in books)
                {
                    dbContext.Entry(book).Collection(b => b.Reviews).Load();
                    Console.WriteLine($"{book.Title}:");
                    if (book.Reviews.Count() <= 0)
                        Console.WriteLine("  No Reviews For This Book!");
                    foreach (var review in book.Reviews)
                    {
                        Console.WriteLine($"  - {review}");
                    }
                }
            }
        }

        public static void GetBooksDataAndReviews_LazyLoading()
        {
            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var books = dbContext.Books.ToList();

                foreach (var book in books)
                {
                    dbContext.Entry(book).Collection(b => b.Reviews).Load();
                    Console.WriteLine($"{book.Title}:");
                    if (book.Reviews.Count() <= 0)
                        Console.WriteLine("  No Reviews For This Book!");
                    foreach (var review in book.Reviews)
                    {
                        Console.WriteLine($"  - {review}");
                    }
                }
            }
        }

        static void Main(string[] args)

        {
            //GetAllBooks();
            //GetBook(1);
            //AddBook(new Book() { Title = "C++", Description = "C++ As Should Be!", PublishedOn = System.DateOnly.Parse("2025-08-10"), Publisher = "Eslam Elsaadany", Price = 150, ImageUrl = "any.com" });
            //GetBooksName();
            //GetBooksPublisherWithThirdChar_a();
            //UpdateNameOfBook(9);
            //DeleteBook(12);
            //GetBooksDataAndReviews_ExplicitLoading();
            //GetBooksDataAndReviews_EagerLoading();
            //GetBooksDataAndReviews_LazyLoading();
        }
    }
}
