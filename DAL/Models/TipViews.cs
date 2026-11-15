using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class TipView
    {
        [Key]
        public int ViewId { get; set; }

        [Required]
        public int TipId { get; set; }
        [ForeignKey("TipId")]
        public Tip Tip { get; set; } = null!;

        // אופציונלי (יכול להיות null לגולש אנונימי)
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required, MaxLength(64)]
        public string SessionId { get; set; } = string.Empty;

        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}
