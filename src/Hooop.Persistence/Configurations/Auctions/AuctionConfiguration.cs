using Hooop.Domain.Auctions;
using Hooop.Domain.Gallery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Configurations.Auctions
{
    internal class AuctionConfiguration : IEntityTypeConfiguration<Auction>
    {
        public void Configure(EntityTypeBuilder<Auction> builder)
        { 
            builder.HasKey(x => x.Id);
            builder.OwnsOne(p => p.Price, money =>
            {
                money.Property(m => m.Value)
                    .HasPrecision(38, 10)
                    .HasColumnName("Price")
                    .IsRequired();
            }).Navigation(p => p.Price).IsRequired();
           
            //builder.HasOne(a => a.Artwork).WithOne(x=>x.Auction).HasForeignKey<Artwork>(x=>x.Id);
            builder.Property(a => a.AuctionStatus).IsRequired();
            builder.Property(a => a.AuctionType).IsRequired();
            builder.Property(a => a.StartDate).IsRequired();
            builder.Property(a => a.EndDate).IsRequired();
            builder.HasMany(a => a.Bids).WithOne(b => b.Auction);
        }
    }
}
