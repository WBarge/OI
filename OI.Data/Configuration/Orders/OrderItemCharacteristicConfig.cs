using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OI.Data.Configuration.ConfigurationTags;
using OI.Data.Model.Orders;

namespace OI.Data.Configuration.Orders;

internal class OrderItemCharacteristicConfig: IEntityTypeConfiguration<OrderItemCharacteristic>,IServiceConfiguration
{
    public void Configure(EntityTypeBuilder<OrderItemCharacteristic> builder)
    {
        builder.ToTable("OrderItemCharacteristic");
        builder.HasKey(oic => oic.Id);

        builder.HasOne(oic => oic.Item)
            .WithMany(oic => oic.Characteristics)
            .HasForeignKey(oic => oic.OrderItemId);

        builder.Property(oic => oic.ProductCharacteristicId)
            .HasColumnName("ProductCharacteristicId")
            .IsRequired();
        builder.Property(oic => oic.ProductId)
            .HasColumnName("ProductId")
            .IsRequired();
        builder.Property(oic => oic.Name)
            .HasColumnName("Name")
            .IsRequired();
        builder.Property(oic => oic.Value)
            .HasColumnName("Value")
            .IsRequired();

    }
}