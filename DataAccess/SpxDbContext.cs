using DomainModels;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class SpxDbContext : DbContext
    {
        public SpxDbContext(DbContextOptions<SpxDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            // Images relation
            modelBuilder.Entity<ProductImage>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Images)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Variants relation
            modelBuilder.Entity<ProductVariant>()
                .HasOne(x => x.Product)
                .WithMany(x => x.Variants)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes (VERY important for sync + search)
            modelBuilder.Entity<Product>()
                .HasIndex(x => x.Handle);

            modelBuilder.Entity<Category>()
                .HasIndex(x => x.Handle);
        }
    }
}
