using Microsoft.EntityFrameworkCore;
using CareerSolutionsAPI.Models;

namespace CareerSolutionsAPI.Data
{
    public class CareerDbContext : DbContext
    {
        public CareerDbContext(DbContextOptions<CareerDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<JobSeeker> JobSeekers { get; set; } = null!;
        public DbSet<Employer> Employers { get; set; } = null!;
        public DbSet<JobPost> JobPosts { get; set; } = null!;
        public DbSet<Application> Applications { get; set; } = null!;
        public DbSet<RecommendedJob> RecommendedJobs { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User → Employer (1:1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.EmployerProfile)
                .WithOne(e => e.User)
                .HasForeignKey<Employer>(e => e.UserId);

            // User → JobSeeker (1:1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.JobSeekerProfile)
                .WithOne(js => js.User)
                .HasForeignKey<JobSeeker>(js => js.UserId);

            // Employer → JobPosts (1:N) keep default cascade
            modelBuilder.Entity<JobPost>()
                .HasOne(jp => jp.Employer)
                .WithMany(e => e.JobPosts)
                .HasForeignKey(jp => jp.EmployerId)
                .OnDelete(DeleteBehavior.Cascade);

            // JobSeeker → Applications (1:N) restrict to avoid cascade path errors
            modelBuilder.Entity<Application>()
                .HasOne(a => a.JobSeeker)
                .WithMany(js => js.Applications)
                .HasForeignKey(a => a.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            // JobPost → Applications (1:N) restrict to avoid cascade path errors
            modelBuilder.Entity<Application>()
                .HasOne(a => a.JobPost)
                .WithMany(jp => jp.Applications)
                .HasForeignKey(a => a.JobPostId)
                .OnDelete(DeleteBehavior.Restrict);

            // RecommendedJob → JobSeeker + JobPost (restrict for safety)
            modelBuilder.Entity<RecommendedJob>()
                .HasOne(r => r.JobSeeker)
                .WithMany()
                .HasForeignKey(r => r.JobSeekerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecommendedJob>()
                .HasOne(r => r.JobPost)
                .WithMany()
                .HasForeignKey(r => r.JobPostId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification → User (1:N) (leave as is, cascade not dangerous here)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
