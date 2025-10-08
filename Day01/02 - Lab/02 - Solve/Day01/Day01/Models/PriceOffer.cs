using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.Models
{
    public class PriceOffer
    {
        public int PriceOfferId { get; set; }
        public decimal NewPrice { get; set; }
        public string? PromotionalText { get; set; }
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public virtual Book Book { get; set; }

        public override string ToString()
        {
            return $"Id:{PriceOfferId}, NewPrice:{NewPrice}, PromotionalText:{PromotionalText}, BookId:{BookId}";
        }
    }
}
