using Microsoft.EntityFrameworkCore;
using MonitoringSystem.Domain.Entities;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<Server> Servers { get; set; }

    public DbSet<Metric> Metrics { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Server>()
            .HasMany(x => x.Metrics)
            .WithOne(x => x.Server)
            .HasForeignKey(x => x.ServerId);

        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, Name = "Admin" }
        );

        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                UserName = "admin",
                Email = "admin@test.com",
                PasswordHash = Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.Create()
                    .ComputeHash(System.Text.Encoding.UTF8.GetBytes("123456"))
                ),
                RoleId = 1
            }
        );

    }
}
