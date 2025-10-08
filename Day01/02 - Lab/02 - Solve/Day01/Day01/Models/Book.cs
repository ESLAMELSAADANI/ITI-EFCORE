using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateOnly PublishedOn { get; set; }
        public string Publisher { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public virtual PriceOffer PriceOffer { get; set; }
        public virtual List<Review> Reviews { get; set; } = new List<Review>();
        public virtual List<Tag> Tags { get; set; } = new List<Tag>();
        public virtual List<BookAuthor> BooksAuthor { get; set; } = new List<BookAuthor>();


        public override string ToString()
        {
            return $"Id:{BookId}, Title:{Title}, Description:{Description}, PublishedOn: {PublishedOn}, Publisher: {Publisher}, Price:{Price:C2}, ImageUrl:{ImageUrl}";
        }
    }
}
