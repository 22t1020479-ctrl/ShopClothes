using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Thêm dòng này
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;
using System.Reflection.Emit;

namespace ShopApi.Infrastructure.Persistence;

// 1. Thay đổi DbContext thành IdentityDbContext<ApplicationUser>
public class ShopDbContext : IdentityDbContext<ApplicationUser>
{

    protected override void OnModelCreating(ModelBuilder modelBuilder) // Đặt là modelBuilder ở đây
    {
        // Phải gọi base trước
        base.OnModelCreating(modelBuilder);

        // Bây giờ các dòng dưới sẽ hết lỗi đỏ
        modelBuilder.Entity<Category>().HasKey(c => c.CategoryId);
        modelBuilder.Entity<Product>().HasKey(p => p.ProductId);
    }
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }

}