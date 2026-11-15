using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace DAL.Models
{
    public class Tip
    {
        [Key]
        public int TipId { get; set; }

        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; } = null!;

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [Required, MaxLength(80)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string MediaType { get; set; } = "image"; // image / video

        [MaxLength(255)]
        public string? MediaPath { get; set; }

        [MaxLength(255)]
        public string? ThumbnailPath { get; set; }

        public int ViewCount { get; set; } = 0;

        public int RatingCount { get; set; } = 0;

        [Column(TypeName = "decimal(2,1)")]
        public decimal RatingAvg { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        // Navigation Properties
        public List<Rating> Ratings { get; set; } = new();
        public List<TipView> TipViews { get; set; } = new();

        public List<Comment> Comments { get; set; } = new();
    }
}
