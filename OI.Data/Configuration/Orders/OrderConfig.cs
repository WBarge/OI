using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OI.Data.Configuration.ConfigurationTags;
using OI.Data.Model.Orders;

namespace OI.Data.Configuration.Orders;

internal class OrderConfig : IEntityTypeConfiguration<Order>,IServiceConfiguration
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Set table name
        builder.ToTable("Orders");
        // Configure primary key
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id)
            .HasColumnName("Id");
        // Configure foreign key relationship
        builder.HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .IsRequired(false);
        builder.Property(o => o.CustomerId)
            .HasColumnName("CustomerId");
        // Configure order number
        builder.Property(o => o.OrderNumber)
            .HasColumnName("OrderNumber")
            .IsRequired();
        // Configure date properties
        builder.Property(o => o.OrderDate)
            .HasColumnName("OrderDate")
            .IsRequired();
        builder.Property(o => o.CompletedDate)
            .HasColumnName("CompletedDate");
        builder.Property(o => o.CompletedBy)
            .HasColumnName("CompletedBy")
            .HasMaxLength(150);
        builder.Property(o => o.CanceledDate)
            .HasColumnName("CanceledDate");
        builder.Property(o=>o.CanceledBy)
            .HasColumnName("CanceledBy")
            .HasMaxLength(150);
        builder.Property(o => o.PoNumber)
            .HasColumnName("PoNumber")
            .HasMaxLength(50);
        builder.Property(o => o.Terms)
            .HasColumnName("Terms")
            .HasMaxLength(200);
        builder.Property(o => o.Via)
            .HasColumnName("Via")
            .HasMaxLength(100);
        // Configure billing address properties
        builder.Property(o => o.BillingAddress1)
            .HasColumnName("BillingAddress1")
            .HasMaxLength(200);
        builder.Property(o => o.BillingAddress2)
            .HasColumnName("BillingAddress2")
            .HasMaxLength(200);
        builder.Property(o => o.BillingCity)
            .HasColumnName("BillingCity")
            .HasMaxLength(100);
        builder.Property(o => o.BillingStateCode)
            .HasColumnName("BillingStateCode")
            .HasMaxLength(2);
        builder.Property(o => o.BillingZipCode)
            .HasColumnName("BillingZipCode")
            .HasMaxLength(10);
        // Configure shipping address properties
        builder.Property(o => o.ShippingAddress1)
            .HasColumnName("ShippingAddress1")
            .HasMaxLength(200);
        builder.Property(o => o.ShippingAddress2)
            .HasColumnName("ShippingAddress2")
            .HasMaxLength(200);
        builder.Property(o => o.ShippingCity)
            .HasColumnName("ShippingCity")
            .HasMaxLength(100);
        builder.Property(o => o.ShippingStateCode)
            .HasColumnName("ShippingStateCode")
            .HasMaxLength(2);
        builder.Property(o => o.ShippingZipCode)
            .HasColumnName("ShippingZipCode")
            .HasMaxLength(10);
        // Configure numeric properties
        builder.Property(o => o.SubTotal)
            .HasColumnName("SubTotal")
            .IsRequired();
        builder.Property(o => o.Shipping)
            .HasColumnName("Shipping")
            .IsRequired();
        builder.Property(o => o.Tax)
            .HasColumnName("Tax")
            .IsRequired();
        builder.Property(o => o.Total)
            .HasColumnName("Total")
            .IsRequired();
        builder.Property(o => o.IsPending)
            .HasColumnName("IsPending")
            .IsRequired();
        // Configure audit properties
        builder.Property(o => o.Created)
            .HasColumnName("Created")
            .ValueGeneratedOnAdd()
            .IsRequired();
        builder.Property(o => o.CreatedBy)
            .HasColumnName("CreatedBy")
            .HasMaxLength(150)
            .IsRequired()
            .HasDefaultValue("System");
        builder.Property(o => o.Modified)
            .HasColumnName("Modified")
            .ValueGeneratedOnUpdate();
        builder.Property(o => o.ModifiedBy)
            .HasColumnName("ModifiedBy")
            .HasMaxLength(150);
        builder.Property(o => o.EstimateId)
            .HasColumnName("EstimateId");
        builder.Property(o => o.OrderId)
            .HasColumnName("OrderId");
        builder.Property(o => o.InvoiceId)
            .HasColumnName("InvoiceId");
        builder.Property(o => o.Notes)
            .HasColumnName("Notes")
            .HasColumnType("nvarchar(max)");
    }

}