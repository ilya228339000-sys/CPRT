using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AutoPartsApp.Data;

public class AppDbContext : DbContext
{
    private readonly IConfiguration? _configuration;

    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public AppDbContext(DbContextOptions<AppDbContext> options, IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<Part> Parts { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<StockItem> Stock { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            var connStr = _configuration?.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=";
            options.UseNpgsql(connStr);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Part>(entity =>
        {
            entity.ToTable("parts", t => t.HasCheckConstraint("CK_parts_unit_price", "unit_price >= 0"));
            entity.HasIndex(p => p.Article).IsUnique();
            entity.Property(p => p.Article).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.Property(p => p.Category).HasMaxLength(100);
            entity.Property(p => p.UnitPrice).HasColumnType("numeric(12,2)");
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("NOW()");
            entity.HasOne(p => p.Supplier)
                  .WithMany(s => s.Parts)
                  .HasForeignKey(p => p.SupplierId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(p => p.Stock)
                  .WithOne(s => s.Part)
                  .HasForeignKey<StockItem>(s => s.PartId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("suppliers");
            entity.Property(s => s.Name).HasMaxLength(200).IsRequired();
            entity.Property(s => s.Phone).HasMaxLength(20);
            entity.Property(s => s.Email).HasMaxLength(254);
            entity.Property(s => s.Address).HasMaxLength(500);
            entity.Property(s => s.CreatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
#pragma warning disable CS0618
            entity.HasCheckConstraint("CK_orders_total_amount", "total_amount >= 0");
            entity.HasCheckConstraint("CK_orders_status",
                "status IN ('new', 'processing', 'completed', 'cancelled')");
#pragma warning restore CS0618
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.Property(o => o.OrderNumber).HasMaxLength(50).IsRequired();
            entity.Property(o => o.Status).HasDefaultValue("new").HasMaxLength(20);
            entity.Property(o => o.TotalAmount).HasColumnType("numeric(14,2)");
            entity.Property(o => o.CreatedAt).HasDefaultValueSql("NOW()");
            entity.HasOne(o => o.Supplier)
                  .WithMany(s => s.Orders)
                  .HasForeignKey(o => o.SupplierId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
#pragma warning disable CS0618
            entity.HasCheckConstraint("CK_order_items_quantity", "quantity >= 1");
            entity.HasCheckConstraint("CK_order_items_unit_price", "unit_price >= 0");
#pragma warning restore CS0618
            entity.Property(i => i.UnitPrice).HasColumnType("numeric(12,2)");
            entity.HasOne(i => i.Order)
                  .WithMany(o => o.Items)
                  .HasForeignKey(i => i.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.Part)
                  .WithMany()
                  .HasForeignKey(i => i.PartId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("stock", t => t.HasCheckConstraint("CK_stock_quantity", "quantity >= 0"));
            entity.Property(s => s.Quantity).HasDefaultValue(0);
            entity.Property(s => s.Location).HasMaxLength(200);
            entity.Property(s => s.UpdatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(100).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role)
                  .HasConversion<string>()
                  .HasDefaultValue(UserRole.Customer);
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");
        });
    }
}
