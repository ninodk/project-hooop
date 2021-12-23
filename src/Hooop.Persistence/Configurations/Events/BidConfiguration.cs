using Hooop.Domain.Common;
using Hooop.Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Configurations.Events
{
    internal class BidConfiguration : EventConfiguration<Bid>
    {
        public override void Configure(EntityTypeBuilder<Bid> builder)
        {
            base.Configure(builder);
            builder.OwnsOne(p => p.Amount, money =>
            {
                money.Property(m => m.Value)
                    .HasPrecision(38, 10)
                    .HasColumnName("Amount")
                    .IsRequired();
            }).Navigation(p => p.Amount).IsRequired();
            builder.HasOne(b => b.Auction).WithMany(a => a.Bids).IsRequired();
        }
    }
}
