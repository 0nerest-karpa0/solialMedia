using Microsoft.EntityFrameworkCore;
using SolcialMedia.Db.Entities;

namespace SolcialMedia.Db
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Follow> Follows { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Follow>()
                .HasOne(f => f.userFolowing)
                .WithMany(u => u.Following)
                .HasForeignKey(f => f.IdFollowing)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Follow>()
                .HasOne(f => f.userFolower)
                .WithMany(u => u.Followers)
                .HasForeignKey(f => f.IdFollower)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
