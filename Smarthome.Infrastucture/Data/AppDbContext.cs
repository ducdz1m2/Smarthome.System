using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Entities.Catalog.Variants;
using Smarthome.Domain.Entities.Identity;
using Smarthome.Domain.Entities.Content;
using Smarthome.Domain.Entities.Sales;
using Smarthome.Domain.Entities.Promotions;
using Smarthome.Domain.Entities.Inventory;
using Smarthome.Domain.Entities.Chat;
using Smarthome.Domain.Entities.Installation;

namespace Smarthome.Infrastucture.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Catalog - additional entities
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductAttributeValue> ProductAttributeValues { get; set; }
        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        // Catalog - Variant entities
        public DbSet<VariantAttribute> VariantAttributes { get; set; }
        public DbSet<VariantValue> VariantValues { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductVariantValue> ProductVariantValues { get; set; }

        // Content - additional entities
        public DbSet<UserAddress> UserAddresses { get; set; }

        // Promotions
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<ProductPromotion> ProductPromotions { get; set; }

        // Sales - additional entities
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<Warranty> Warranties { get; set; }
        public DbSet<WarrantyClaim> WarrantyClaims { get; set; }

        // Inventory
        public DbSet<InventoryLog> InventoryLogs { get; set; }
        public DbSet<StockEntry> StockEntries { get; set; }
        public DbSet<StockEntryDetail> StockEntryDetails { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }

        // Chat
        public DbSet<ChatMessage> ChatMessages { get; set; }

        // Installation
        public DbSet<TechnicianProfile> TechnicianProfiles { get; set; }
        public DbSet<InstallationSlot> InstallationSlots { get; set; }
        public DbSet<InstallationBooking> InstallationBookings { get; set; }
        public DbSet<TechnicianReview> TechnicianReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure composite key for ProductPromotion
            modelBuilder.Entity<ProductPromotion>()
                .HasKey(pp => new { pp.ProductId, pp.PromotionId });

            // Configure composite key for ProductVariantValue
            modelBuilder.Entity<ProductVariantValue>()
                .HasKey(pvv => new { pvv.ProductVariantId, pvv.VariantValueId });

            // Configure table names to match existing database schema
            modelBuilder.Entity<ProductAttribute>()
                .ToTable("ProductAttribute");

            modelBuilder.Entity<ProductAttributeValue>()
                .ToTable("ProductAttributeValue");

            modelBuilder.Entity<ProductComment>()
                .ToTable("ProductComment");

            modelBuilder.Entity<ProductImage>()
                .ToTable("ProductImage");

            modelBuilder.Entity<UserAddress>()
                .ToTable("UserAddress");

            modelBuilder.Entity<OrderStatusHistory>()
                .ToTable("OrderStatusHistory");

            // Configure Variant entity table names
            modelBuilder.Entity<VariantAttribute>()
                .ToTable("VariantAttribute");

            modelBuilder.Entity<VariantValue>()
                .ToTable("VariantValue");

            modelBuilder.Entity<ProductVariant>()
                .ToTable("ProductVariant");

            modelBuilder.Entity<ProductVariantValue>()
                .ToTable("ProductVariantValue");

            // Configure decimal precision
            modelBuilder.Entity<Coupon>()
                .Property(c => c.DiscountValue)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MinOrderAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Coupon>()
                .Property(c => c.MaxDiscountAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Promotion>()
                .Property(p => p.DiscountPercent)
                .HasColumnType("decimal(5,2)");

            // Configure decimal precision for inventory
            modelBuilder.Entity<StockEntryDetail>()
                .Property(s => s.UnitCost)
                .HasColumnType("decimal(18,2)");

            // Configure decimal precision for Installation entities
            modelBuilder.Entity<InstallationBooking>()
                .Property(b => b.Fee)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<InstallationSlot>()
                .Property(s => s.BaseFee)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<InstallationSlot>()
                .Property(s => s.DistanceSurcharge)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<TechnicianProfile>()
                .Property(t => t.Rating)
                .HasColumnType("decimal(3,2)");

            // Configure decimal precision for ProductVariant
            modelBuilder.Entity<ProductVariant>()
                .Property(pv => pv.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ProductVariant>()
                .Property(pv => pv.CompareAtPrice)
                .HasColumnType("decimal(18,2)");
        }
    }
}
