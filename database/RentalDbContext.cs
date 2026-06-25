using Microsoft.EntityFrameworkCore;
using rental_manager.model;

namespace rental_manager.database;

/// <summary>
/// DataBase
/// </summary>
public class RentalDbContext(DbContextOptions<RentalDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<RentalOrder> RentalOrders { get; set; }
    public DbSet<RentalItem> RentalItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(50);
            entity.Property(x => x.TotalPenaltyAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SerialNumber).HasMaxLength(100).IsRequired();
            entity.Property(x => x.DailyRate).HasPrecision(18, 2);
            entity.Property(x => x.DepositAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            entity.HasIndex(x => x.SerialNumber).IsUnique();
        });

        modelBuilder.Entity<RentalOrder>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.ReturnComment).HasMaxLength(1000);
            entity.Property(x => x.RentalSubtotal).HasPrecision(18, 2);
            entity.Property(x => x.DiscountAmount).HasPrecision(18, 2);
            entity.Property(x => x.DepositTotal).HasPrecision(18, 2);
            entity.Property(x => x.PenaltyAmount).HasPrecision(18, 2);
            entity.Property(x => x.DamageFee).HasPrecision(18, 2);
            entity.Property(x => x.PlannedAmount).HasPrecision(18, 2);
            entity.Property(x => x.FinalAmount).HasPrecision(18, 2);

            entity.HasMany(x => x.Items)
                .WithOne(x => x.RentalOrder)
                .HasForeignKey(x => x.RentalOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Payment)
                .WithOne(x => x.RentalOrder)
                .HasForeignKey<Payment>(x => x.RentalOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RentalItem>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EquipmentName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.UnitDailyRate).HasPrecision(18, 2);
            entity.Property(x => x.UnitDepositAmount).HasPrecision(18, 2);
            entity.Property(x => x.LineRentalAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.PaidAmount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(x => x.Method).HasMaxLength(100);
        });

        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.EquipmentName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.ResultComment).HasMaxLength(1000);
            entity.Property(x => x.EstimatedCost).HasPrecision(18, 2);
            entity.Property(x => x.ActualCost).HasPrecision(18, 2);
            entity.Property(x => x.Quantity).HasDefaultValue(1);
        });
    }
}
