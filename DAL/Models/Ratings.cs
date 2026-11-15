using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Rating
    {
        [Key]
        public int RatingId { get; set; }

        [Required]
        public int TipId { get; set; }
        [ForeignKey("TipId")]
        public Tip Tip { get; set; } = null!;

        [Required]
        public byte Score { get; set; } // 1-5

    }
}
