using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public virtual List<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        public override string ToString()
        {
            return $"Id:{AuthorId}, Name:{Name}";
        }
    }
}
