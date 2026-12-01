using Microsoft.EntityFrameworkCore;
using webdaythethao.Models;
namespace webdaythethao.Data;
public class ApplicationDbContext : DbContext
{
 public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options){}
 public DbSet<Brand> Brands=>Set<Brand>(); public DbSet<Category> Categories=>Set<Category>(); public DbSet<Product> Products=>Set<Product>(); public DbSet<ProductVariant> ProductVariants=>Set<ProductVariant>(); public DbSet<ProductImage> ProductImages=>Set<ProductImage>(); public DbSet<Customer> Customers=>Set<Customer>(); public DbSet<Address> Addresses=>Set<Address>(); public DbSet<Cart> Carts=>Set<Cart>(); public DbSet<CartItem> CartItems=>Set<CartItem>(); public DbSet<Order> Orders=>Set<Order>(); public DbSet<OrderItem> OrderItems=>Set<OrderItem>(); public DbSet<Wishlist> Wishlists=>Set<Wishlist>(); public DbSet<Review> Reviews=>Set<Review>(); public DbSet<Voucher> Vouchers=>Set<Voucher>();
 protected override void OnModelCreating(ModelBuilder m)
 {
  base.OnModelCreating(m);
  m.Entity<Brand>().HasIndex(x=>x.Slug).IsUnique(); m.Entity<Category>().HasIndex(x=>x.Slug).IsUnique(); m.Entity<Product>().HasIndex(x=>x.Slug).IsUnique(); m.Entity<ProductVariant>().HasIndex(x=>x.Sku).IsUnique(); m.Entity<Customer>().HasIndex(x=>x.Email).IsUnique(); m.Entity<Order>().HasIndex(x=>x.OrderCode).IsUnique(); m.Entity<Voucher>().HasIndex(x=>x.Code).IsUnique(); m.Entity<Wishlist>().HasIndex(x=>new{x.CustomerId,x.ProductId}).IsUnique();
  m.Entity<Cart>().HasOne(x=>x.Customer).WithMany().HasForeignKey(x=>x.CustomerId).OnDelete(DeleteBehavior.Restrict);
  m.Entity<Order>().HasOne(x=>x.Customer).WithMany(x=>x.Orders).HasForeignKey(x=>x.CustomerId).OnDelete(DeleteBehavior.Restrict);
 }
}
