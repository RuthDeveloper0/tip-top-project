using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? ImagePath { get; set; }

        // Navigation Properties
        public List<Tip> Tips { get; set; } = new();
        public List<CategorySubscription> Subscriptions { get; set; } = new(); 
    }
}
