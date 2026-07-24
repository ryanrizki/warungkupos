using Microsoft.EntityFrameworkCore;
using WarungKuPos.Models;

namespace WarungKuPos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionItem> TransactionItems => Set<TransactionItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(e =>
        {
            e.Property(p => p.DiscountPercent).HasColumnType("decimal(5,2)");
            e.Property(p => p.VoucherAmount).HasColumnType("decimal(18,2)");
            e.Property(p => p.Total).HasColumnType("decimal(18,2)");
            e.Property(p => p.GrandTotal).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<TransactionItem>(e =>
        {
            e.Property(p => p.Price).HasColumnType("decimal(18,2)");
            e.Property(p => p.Subtotal).HasColumnType("decimal(18,2)");
            e.HasOne(p => p.Transaction)
                .WithMany(t => t.Items)
                .HasForeignKey(p => p.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
