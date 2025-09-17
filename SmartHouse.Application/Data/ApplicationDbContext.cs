using Microsoft.EntityFrameworkCore;
using SmartHouse.Domain.Models.DBModels;

namespace SmartHouse.Application.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<UtilityBill> UtilityBills { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<ItemUsageLog> ItemUsageLogs { get; set; }
    public DbSet<ItemRunOutLog> ItemRunOutLogs { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
        });

        // Location configuration
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Many locations for one user relationship
            entity.HasOne(l => l.User)
                  .WithMany(u => u.Locations)
                  .HasForeignKey(l => l.UserId)
                  .HasConstraintName("FK_Locations_Users_UserId")
                  .OnDelete(DeleteBehavior.Cascade);

            // Composite index for user-specific location name uniqueness
            entity.HasIndex(l => new { l.UserId, l.Name }).IsUnique();
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired();
            entity.HasIndex(e => e.Token).IsUnique();
            entity.Property(e => e.ExpiryDate).IsRequired();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Color).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Icon).HasMaxLength(500);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // User relationship
            entity.HasOne(c => c.User)
                  .WithMany(u => u.Categories)
                  .HasForeignKey(c => c.UserId)
                  .HasConstraintName("FK_Categories_Users_UserId")
                  .OnDelete(DeleteBehavior.Cascade);

            // Composite index for user-specific category name uniqueness
            entity.HasIndex(c => new { c.UserId, c.Name }).IsUnique();
        });

        // UtilityBill configuration
        modelBuilder.Entity<UtilityBill>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
            entity.Property(e => e.Currency).IsRequired().HasMaxLength(10);
            entity.Property(e => e.BillDate).IsRequired();
            entity.Property(e => e.DueDate).IsRequired();
            entity.Property(e => e.IsPaid).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ProviderName).HasMaxLength(200);
            entity.Property(e => e.MeterReading).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ConsumptionUnits).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();

            // User relationship
            entity.HasOne(u => u.User)
                  .WithMany()
                  .HasForeignKey(u => u.UserId)
                  .HasConstraintName("FK_UtilityBills_Users_UserId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Item configuration
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CategoryId).IsRequired();
            entity.Property(e => e.LocationId).IsRequired();
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Manufacturer).HasMaxLength(100);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Category relationship
            entity.HasOne(i => i.Category)
                  .WithMany(c => c.Items)
                  .HasForeignKey(i => i.CategoryId)
                  .HasConstraintName("FK_Items_Categories_CategoryId")
                  .OnDelete(DeleteBehavior.Restrict);

            // Location relationship
            entity.HasOne(i => i.Location)
                  .WithMany(l => l.Items)
                  .HasForeignKey(i => i.LocationId)
                  .HasConstraintName("FK_Items_Locations_LocationId")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}