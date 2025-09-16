using Microsoft.EntityFrameworkCore;
using CareerSolutionsAPI.Models;
namespace CareerSolutionsAPI.Data
{
public class CareerDbContext : DbContext
{
    public CareerDbContext(DbContextOptions<CareerDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Employer> Employers { get; set; }
    public DbSet<JobPost> JobPosts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasOne(u => u.EmployerProfile)
            .WithOne(e => e.User)
            .HasForeignKey<Employer>(e => e.UserId);

        modelBuilder.Entity<Employer>()
            .HasMany(e => e.JobPosts)
            .WithOne(j => j.Employer)
            .HasForeignKey(j => j.EmployerId);
    }
}
}