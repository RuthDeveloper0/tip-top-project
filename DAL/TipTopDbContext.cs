using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class TipTopDbContext : DbContext
    {
        // 1. בנאי ריק עבור צרכי Migrations
        public TipTopDbContext()
        {
        }

        // 2. הבנאי הרגיל עבור ה-Dependency Injection בריצה הרגילה
        public TipTopDbContext(DbContextOptions<TipTopDbContext> options) : base(options)
        {
        }

        // הגדרת ספק הנתונים ומחרוזת החיבור עבור פעולות Design-time (כמו Migrations)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TipsWebsiteDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        // אוספים עבור הטבלאות
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tip> Tips { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<TipView> TipViews { get; set; }
        public DbSet<CategorySuggestion> CategorySuggestions { get; set; }
        public DbSet<PasswordReset> PasswordResets { get; set; }
        public DbSet<CategorySubscription> CategorySubscriptions { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<CategorySubscription>()
                .HasIndex(cs => new { cs.UserId, cs.CategoryId })
                .IsUnique();

            modelBuilder.Entity<TipView>()
                .HasOne(tv => tv.User)
                .WithMany(u => u.TipViews)
                .HasForeignKey(tv => tv.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CategorySuggestion>()
                .HasOne(cs => cs.User)
                .WithMany(u => u.SubmittedSuggestions)
                .HasForeignKey(cs => cs.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CategorySuggestion>()
                .HasOne(cs => cs.DecidedByUser)
                .WithMany(u => u.DecidedSuggestions)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}