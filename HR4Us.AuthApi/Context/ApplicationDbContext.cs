using HR4Us.AuthApi.Model;
using Microsoft.EntityFrameworkCore;

namespace HR4Us.AuthApi.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserRole>()
            .HasKey(x => new { x.UserId, x.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(x => x.User)
            .WithMany(x => x.UserRole)
            .HasForeignKey(x => x.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(x => x.Role)
            .WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.RoleId);

        modelBuilder.Entity<Client>()
            .HasOne(x => x.User)
            .WithMany(x => x.Clients)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Role>()
            .HasData(new Role()
            {
                Key = 1,
                Description = "First Admin",
                Name = "admin",
            },
            new Role()
            {
                Key = 2,
                Description = "First Student",
                Name = "student",
            });

        modelBuilder.Entity<Client>()
            .HasData(new Client
            {
                Key = 1,
                ClientId = "101",
                Name = "Mobile",
                ClientUrl = "Mobile.WhatsUp",
                UserId = 1
            },
            new Client
            {
                Key = 2,
                ClientId = "102",
                Name = "Laptop",
                ClientUrl = "Laptop.WhatsUp",
                UserId = 1
            });

        modelBuilder.Entity<User>()
            .HasData(new User
            {
                Key = 1,
                Email = "admin@example.com",
                Firstname = "System",
                Lastname = "Admin",
                Password = "hashedpassword"
            });
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<SigningKey> SigningKeys { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
}
