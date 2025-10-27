using Microsoft.EntityFrameworkCore;
using ITI_Raqmiya_MVC.Models;

namespace ITI_Raqmiya_MVC.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);
            
            builder.Property(c => c.CreatedAt)
                .IsRequired();
                
            builder.Property(c => c.UpdatedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.CartItems)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(c => c.UserId)
                .IsUnique(); // One cart per user
        }
    }

    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(ci => ci.Id);
            
            builder.Property(ci => ci.Quantity)
                .IsRequired()
                .HasDefaultValue(1);
                
            builder.Property(ci => ci.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
                
            builder.Property(ci => ci.AddedAt)
                .IsRequired();

            // Relationships
            builder.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique(); // One cart item per product per cart
        }
    }
}
