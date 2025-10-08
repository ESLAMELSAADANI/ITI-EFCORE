using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.Models
{
    public class Tag
    {
        public int TagId { get; set; }
        public virtual List<Book> Books { get; set; } = new List<Book>();

        public override string ToString()
        {
            return $"Id:{TagId}";
        }
    }
}
