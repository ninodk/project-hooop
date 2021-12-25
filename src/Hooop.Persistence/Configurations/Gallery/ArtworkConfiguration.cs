using Hooop.Domain.Auctions;
using Hooop.Domain.Gallery;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Configurations.Gallery
{
    //dit mag een internal classe zijn
    internal class ArtworkConfiguration : IEntityTypeConfiguration<Artwork>
    {
        public void Configure(EntityTypeBuilder<Artwork> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(250).IsRequired();
            builder.Property(p => p.Marketstatus).IsRequired();
            builder.HasOne(p => p.Category).WithMany().IsRequired();
            builder.HasOne(p => p.Auction).WithOne(a => a.Artwork).HasForeignKey<Auction>(s => s.ArtworkId);
            //  builder.HasOne(p => p.User).WithMany(p=>p.Artworks);                                                                                      
            //  builder.HasMany(p => p.Properties).WithMany(p=>p.n).IsRequired();

        }
    }
}
