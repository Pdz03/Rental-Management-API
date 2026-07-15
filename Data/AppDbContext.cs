using Microsoft.EntityFrameworkCore;
using RentalManagementApi.Models;

namespace RentalManagementApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Mobil> Mobils => Set<Mobil>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RentalTransaction> RentalTransactions => Set<RentalTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Mobil>()
            .HasIndex(m => m.NomorPolisi)
            .IsUnique();

        modelBuilder.Entity<Mobil>()
            .Property(m => m.HargaSewaPerHari)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<RentalTransaction>()
            .Property(t => t.TotalHarga)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<RentalTransaction>()
            .HasOne(t => t.Mobil)
            .WithMany()
            .HasForeignKey(t => t.MobilId);

        modelBuilder.Entity<RentalTransaction>()
            .HasOne(t => t.Customer)
            .WithMany()
            .HasForeignKey(t => t.CustomerId);
    }
}
