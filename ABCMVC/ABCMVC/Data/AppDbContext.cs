using Microsoft.EntityFrameworkCore;
using ABCMVC.Models;

namespace ABCMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<OrderSql> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // IGNORE ALL TABLE STORAGE ENTITIES
            modelBuilder.Ignore<Models.Customer>();
            modelBuilder.Ignore<Models.TableStorage.Order>();
            modelBuilder.Ignore<Models.TableStorage.Product>();

            // Configure relationships if needed
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
                entity.Property(u => u.Role).HasMaxLength(20).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(100);
                entity.HasIndex(u => u.Username).IsUnique();
            });

            // Configure Cart to match existing table
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Carts");
                entity.HasKey(c => c.Id);
                entity.HasOne(c => c.User)
                      .WithMany()
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure CartItem to match existing table
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItems");
                entity.HasKey(ci => ci.Id);
                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.Items)
                      .HasForeignKey(ci => ci.CartId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.Property(ci => ci.ProductId).HasMaxLength(100).IsRequired();
            });


            modelBuilder.Entity<OrderSql>(entity =>
            {
                
                entity.HasKey(o => o.Id);
                entity.HasOne(o => o.User)
                      .WithMany()
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.Property(o => o.Status).HasMaxLength(50).HasDefaultValue("Pending");

                Microsoft.EntityFrameworkCore.Metadata.Builders.PropertyBuilder<double> propertyBuilder = entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            });
        }
    }
}
