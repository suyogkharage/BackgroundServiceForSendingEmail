using Microsoft.EntityFrameworkCore;
using OrdersBGService.Models;

namespace OrdersBGService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Orders> Orders => Set<Orders>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<EmailQueue> EmailQueue => Set<EmailQueue>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Orders>(e =>
            {
                e.ToTable("Orders");
                e.Property(x => x.CustomerEmail).IsRequired().HasMaxLength(255);
                e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                e.HasMany(o => o.Items).WithOne(i => i.Orders!).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(e =>
            {
                e.ToTable("OrderItems");
                e.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<EmailQueue>(e =>
            {
                e.ToTable("EmailQueue");
                e.Property(x => x.ToEmail).IsRequired().HasMaxLength(255);
                e.Property(x => x.Subject).IsRequired().HasMaxLength(255);
                e.Property(x => x.IsSent).HasDefaultValue(false);
                e.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                e.Property(x => x.Attempts).HasDefaultValue(0);
            });
        }
    }
}
