using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace DAL.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(20)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = "contributor"; // contributor / admin


        // Navigation Properties (קשרי גומלין)
        public List<Tip> Tips { get; set; } = new();
        public List<Rating> Ratings { get; set; } = new();
        public List<TipView> TipViews { get; set; } = new();
        public List<PasswordReset> PasswordResets { get; set; } = new();

        // הטבלאות החדשות:
        public List<CategorySubscription> Subscriptions { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();

        [InverseProperty("User")]
        public List<CategorySuggestion> SubmittedSuggestions { get; set; } = new();

        [InverseProperty("DecidedByUser")]
        public List<CategorySuggestion> DecidedSuggestions { get; set; } = new();
    }
}
