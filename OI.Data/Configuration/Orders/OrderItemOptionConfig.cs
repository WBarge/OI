using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OI.Data.Configuration.ConfigurationTags;
using OI.Data.Model.Orders;

namespace OI.Data.Configuration.Orders;

internal class OrderItemOptionConfig: IEntityTypeConfiguration<OrderItemOption>,IServiceConfiguration
{
    public void Configure(EntityTypeBuilder<OrderItemOption> builder)
    {
        builder.ToTable("OrderItemOptions");
        builder.HasKey(oio => oio.Id);

        builder.HasOne(oio => oio.Item)
            .WithMany(oio => oio.Options)
            .HasForeignKey(oio => oio.OrderItemId);

        builder.Property(oio => oio.ProductOptionId)
            .HasColumnName("ProductOptionId")
            .IsRequired();
        builder.Property(oio => oio.OptionId)
            .HasColumnName("OptionId")
            .IsRequired();
        builder.Property(oio => oio.ProductId)
            .HasColumnName("ProductId")
            .IsRequired();
        builder.Property(oio => oio.Name)
            .HasColumnName("Name")
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(oio => oio.Price)
            .HasColumnName("Price")
            .IsRequired();
    }
}