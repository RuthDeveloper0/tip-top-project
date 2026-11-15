using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class CategorySuggestion
    {
        [Key]
        public int SuggestionId { get; set; }

        // המציע (אופציונלי)
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required, MaxLength(100)]
        public string SuggesterEmail { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string SuggestedName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "pending"; // pending / approved / rejected
        public User? DecidedByUser { get; set; }

        [MaxLength(255)]
        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DecidedAt { get; set; }
    }
}
