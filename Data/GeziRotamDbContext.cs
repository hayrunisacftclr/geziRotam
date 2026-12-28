using GeziRotam.Models;
using Microsoft.EntityFrameworkCore;

namespace GeziRotam.Data;

public class GeziRotamDbContext : DbContext
{
    public GeziRotamDbContext(DbContextOptions<GeziRotamDbContext> options) : base(options)
    {
    }

    public DbSet<City> Cities => Set<City>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRoute> UserRoutes => Set<UserRoute>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
            entity.HasKey(c => c.CityID);
            entity.Property(c => c.CityName).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.CityName).IsUnique();
            entity.Property(c => c.Description).IsRequired().HasMaxLength(1000);
            entity.Property(c => c.ImageUrl).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.ToTable("Places", tb =>
            {
                tb.HasTrigger("trg_Places_AfterUpdate_Deactivate");
                tb.HasCheckConstraint("CK_Places_EntranceFee", "[EntranceFee] >= 0");
                tb.HasCheckConstraint("CK_Places_Category", "[Category] IN (N'Tarihi', N'Müze', N'Doğa', N'Restoran')");
            });
            entity.HasKey(p => p.PlaceID);
            entity.Property(p => p.PlaceName).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Category).IsRequired().HasMaxLength(50);
            entity.Property(p => p.Description).IsRequired().HasMaxLength(1000);
            entity.Property(p => p.Address).IsRequired().HasMaxLength(300);
            entity.Property(p => p.EntranceFee).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
            entity.Property(p => p.ImageUrl).IsRequired().HasMaxLength(255);
            entity.Property(p => p.IsActive).HasDefaultValue(true);

            entity.HasOne(p => p.City)
                  .WithMany(c => c.Places)
                  .HasForeignKey(p => p.CityID)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Food>(entity =>
        {
            entity.ToTable("Foods");
            entity.HasKey(f => f.FoodID);
            entity.Property(f => f.FoodName).IsRequired().HasMaxLength(150);
            entity.Property(f => f.Description).IsRequired().HasMaxLength(1000);
            entity.Property(f => f.ImageUrl).IsRequired().HasMaxLength(255);

            entity.HasOne(f => f.City)
                  .WithMany(c => c.Foods)
                  .HasForeignKey(f => f.CityID)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", tb =>
            {
                tb.HasCheckConstraint("CK_Users_Role", "[Role] IN (N'User', N'Admin')");
            });
            entity.HasKey(u => u.UserID);
            entity.Property(u => u.FullName).IsRequired().HasMaxLength(120);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Password).IsRequired().HasMaxLength(200);
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20).HasDefaultValue("User");
        });

        modelBuilder.Entity<UserRoute>(entity =>
        {
            entity.ToTable("UserRoutes", tb =>
            {
                tb.HasTrigger("trg_UserRoutes_AfterDelete_Reorder");
                tb.HasCheckConstraint("CK_UserRoutes_StopOrder", "[StopOrder] >= 1");
            });
            entity.HasKey(ur => ur.RouteID);
            entity.Property(ur => ur.StopOrder).IsRequired();
            entity.HasIndex(ur => new { ur.UserID, ur.PlaceID }).IsUnique();

            entity.HasOne(ur => ur.User)
                  .WithMany(u => u.UserRoutes)
                  .HasForeignKey(ur => ur.UserID)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Place)
                  .WithMany(p => p.UserRoutes)
                  .HasForeignKey(ur => ur.PlaceID)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
