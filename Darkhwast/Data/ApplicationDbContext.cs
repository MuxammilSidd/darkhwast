using Microsoft.EntityFrameworkCore;
using Darkhwast.Models;

namespace Darkhwast.Data
{
    /// <summary>
    /// Application database context for Entity Framework Core.
    /// Defines all DbSets and configures relationships.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintAssignment> ComplaintAssignments { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraint on User email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // User -> Role relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint -> User (SubmittedBy) relationship
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.SubmittedByUser)
                .WithMany(u => u.Complaints)
                .HasForeignKey(c => c.SubmittedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint -> Category relationship
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Category)
                .WithMany(cat => cat.Complaints)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // ComplaintAssignment -> Complaint (one-to-one)
            modelBuilder.Entity<ComplaintAssignment>()
                .HasOne(ca => ca.Complaint)
                .WithOne(c => c.Assignment)
                .HasForeignKey<ComplaintAssignment>(ca => ca.ComplaintId)
                .OnDelete(DeleteBehavior.Cascade);

            // ComplaintAssignment -> User (AssignedTo) relationship
            modelBuilder.Entity<ComplaintAssignment>()
                .HasOne(ca => ca.AssignedToUser)
                .WithMany(u => u.Assignments)
                .HasForeignKey(ca => ca.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
