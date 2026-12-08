
using Book_Store.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Book_Store.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books => Set<Book>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Publisher> Publishers => Set<Publisher>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<FlashSale> FlashSales => Set<FlashSale>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<Book>(e =>
            {
                e.HasIndex(x => x.ASIN).IsUnique();
                e.Property(x => x.Price).HasPrecision(18, 2);
                e.Property(x => x.DiscountPercentage).HasPrecision(5, 2);
                e.HasOne(x => x.Category).WithMany(c => c.Books)
                    .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Publisher).WithMany(p => p.Books)
                    .HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<Coupon>(e =>
            {
                e.HasIndex(x => x.Code).IsUnique();
                e.Property(x => x.DiscountPercentage).HasPrecision(5, 2);
            });

            b.Entity<FlashSale>().Property(x => x.SalePrice).HasPrecision(18, 2);

            b.Entity<Review>(e =>
            {
                e.HasIndex(x => new { x.UserId, x.BookId }).IsUnique();
                e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
            });

            b.Entity<CartItem>().HasIndex(x => new { x.UserId, x.BookId }).IsUnique();
            b.Entity<WishlistItem>().HasIndex(x => new { x.UserId, x.BookId }).IsUnique();

            b.Entity<Order>(e =>
            {
                e.Property(x => x.Subtotal).HasPrecision(18, 2);
                e.Property(x => x.DiscountAmount).HasPrecision(18, 2);
                e.Property(x => x.Tax).HasPrecision(18, 2);
                e.Property(x => x.ShippingCost).HasPrecision(18, 2);
                e.Property(x => x.Total).HasPrecision(18, 2);
                e.Property(x => x.Status).HasConversion<string>();
                e.HasOne(x => x.User).WithMany(u => u.Orders)
                    .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<OrderItem>(e =>
            {
                e.Property(x => x.UnitPrice).HasPrecision(18, 2);
                e.HasOne(x => x.Book).WithMany(bk => bk.OrderItems)
                    .HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}