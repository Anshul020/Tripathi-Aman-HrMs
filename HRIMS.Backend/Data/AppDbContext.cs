using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HRIMS.Backend.Data.Models;

namespace HRIMS.Backend.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<JobOpening> JobOpenings { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<PerformanceReview> PerformanceReviews { get; set; }
        public DbSet<AttritionRecord> AttritionRecords { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships if needed
            builder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<JobOpening>()
                .HasOne(j => j.Department)
                .WithMany(d => d.JobOpenings)
                .HasForeignKey(j => j.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Candidate>()
                .HasOne(c => c.JobOpening)
                .WithMany(j => j.Candidates)
                .HasForeignKey(c => c.JobOpeningId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
