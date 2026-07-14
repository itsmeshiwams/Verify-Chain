using Microsoft.EntityFrameworkCore;
using VerifyChain.Models.Auth;
using VerifyChain.Models.Certificates;
using VerifyChain.Models.Payment;

namespace VerifyChain.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Institution> Institutions { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Marks> Marks { get; set; }
        public DbSet<Ticket> Ticket { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Marks>()
                .HasOne(m => m.Course)
                .WithMany(c => c.Marks)  
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Marks>()
                .HasOne(m => m.Certificate)
                .WithMany(c => c.Marks) 
                .HasForeignKey(m => m.CertificateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Certificate>(entity =>
            {
                entity.HasOne(c => c.User)
                    .WithMany()
                    .HasForeignKey(c => c.UserID)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Certificate_User");

                entity.HasOne(c => c.Issuer)
                    .WithMany()
                    .HasForeignKey(c => c.IssuerId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Certificate_Institution");
            });

            modelBuilder.Entity<Institution>(entity =>
            {
                entity.HasIndex(i => i.ShortCode)
                    .IsUnique();

                entity.Property(i => i.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }
    }
}
