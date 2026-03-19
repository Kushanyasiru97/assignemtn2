using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using static backend.Models.Model;


namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<LocationDetail> Location_Details { get; set; }
        public DbSet<PurchaseBillItem> PurchaseBillItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LocationDetail>(entity =>
            {
                entity.ToTable("Location_Details");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Location_Code).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Location_Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<PurchaseBillItem>(entity =>
            {
                entity.ToTable("PurchaseBillItems");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Item).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Batch).IsRequired().HasMaxLength(100);
                entity.Property(e => e.StandardCost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.StandardPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Margin).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Discount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalSelling).HasColumnType("decimal(18,2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

