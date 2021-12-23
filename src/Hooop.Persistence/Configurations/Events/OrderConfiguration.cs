using Hooop.Domain.Events.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Configurations.Events
{
    internal class OrderConfiguration : EventConfiguration<Order>
    {
        public override void Configure(EntityTypeBuilder<Order> builder)
        {
            base.Configure(builder);
            builder.OwnsOne(p => p.DeliveryDate, date =>
            {
                date.Property(m => m.Date)
                    .HasColumnName("DeliveryDate")
                    .IsRequired();
            }).Navigation(p => p.DeliveryDate).IsRequired();
            builder.OwnsOne(p => p.ShippingAddress, address =>
            {
                address.Property(m => m.Street)
                    .HasColumnName("Street")
                    .IsRequired();
                address.Property(m => m.City)
                    .HasColumnName("City")
                    .IsRequired();
                address.Property(m => m.Country)
                    .HasColumnName("Country")
                    .IsRequired();
                address.Property(m => m.Postalcode)
                    .HasColumnName("Postalcode")
                    .IsRequired();
                address.Property(m => m.Province)
                    .HasColumnName("Province")
                    .IsRequired();

            }).Navigation(p => p.DeliveryDate).IsRequired();
            builder.Property(o => o.DeliveryOption).IsRequired();

        }
    }
}
