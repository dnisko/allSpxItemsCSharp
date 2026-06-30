using DomainModels;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class SpxDbContext : DbContext
    {
        public SpxDbContext(DbContextOptions<SpxDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //ProductCategory many-to-many relationship
            modelBuilder.Entity<ProductCategory>()
                .HasKey(pc => new
                {
                    pc.ProductId,
                    pc.CategoryId
                });

            modelBuilder.Entity<ProductCategory>()
                .HasOne(pc => pc.Product)
                .WithMany(p => p.ProductCategories)
                .HasForeignKey(pc => pc.ProductId);

            modelBuilder.Entity<ProductCategory>()
                .HasIndex(x => new { x.ProductId, x.CategoryId });

            modelBuilder.Entity<ProductCategory>()
                .HasOne(pc => pc.Category)
                .WithMany(c => c.ProductCategories)
                .HasForeignKey(pc => pc.CategoryId);

            // Product
            modelBuilder.Entity<Product>()
                .Property(x => x.Title)
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(x => x.Handle)
                .HasMaxLength(255)
                .IsRequired();

            // Category
            modelBuilder.Entity<Category>()
                .Property(x => x.Title)
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<Category>()
                .Property(x => x.Handle)
                .HasMaxLength(255)
                .IsRequired();

            // Tags conversion
            modelBuilder.Entity<Product>()
                .Property(x => x.Tags)
                .HasConversion(
                    v => string.Join('|', v),
                    v => v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            // Images relation
            modelBuilder.Entity<ProductImage>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductImage>()
                .Property(x => x.Src)
                .IsRequired();

            // Variants relation
            modelBuilder.Entity<ProductVariant>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Variants)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductVariant>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            // Indexes (VERY important for sync + search)
            modelBuilder.Entity<Product>()
                .HasIndex(x => x.Handle);

            modelBuilder.Entity<Product>()
                .HasIndex(x => x.ShopifyId)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(x => x.Handle);

            modelBuilder.Entity<Category>()
                .HasIndex(x => x.ShopifyId)
                .IsUnique();
        }
    }
}
