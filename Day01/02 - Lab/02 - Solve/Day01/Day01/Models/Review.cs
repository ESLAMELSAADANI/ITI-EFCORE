using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day01.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        [Required]
        public string? VoterName { get; set; }
        public int NumStars { get; set; }
        [MaxLength(80)]
        public string? Comment { get; set; }
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public virtual Book Book { get; set; }

        public override string ToString()
        {
            return $"Id:{ReviewId}, VoterName:{VoterName}, NumStars:{NumStars}, Comment:{Comment}, BookId:{BookId}";
        }
    }
}
