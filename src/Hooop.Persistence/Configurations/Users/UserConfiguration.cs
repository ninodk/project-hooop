using Hooop.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Configurations.Users
{
    //dit mag een internal classe zijn
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.OwnsOne(o => o.Name, userName =>
            {
                userName.Property(d => d.Firstname).HasColumnName("Firstname").IsRequired();
                userName.Property(d => d.Lastname).HasColumnName("Lastname").IsRequired();
            });
            builder.OwnsOne(c => c.Address, address =>
            {
                address.Property(a => a.Street).HasColumnName("Street").IsRequired();
                address.Property(a => a.Postalcode).HasColumnName("Postalcode").IsRequired();
                address.Property(a => a.City).HasColumnName("City").IsRequired();
                address.Property(a => a.Country).HasColumnName("Country").IsRequired();
            }).Navigation(c => c.Address).IsRequired();

            builder.Property(u=>u.Email).HasMaxLength(128).IsRequired();
            builder.Property(u=>u.Phonenumber).HasMaxLength(32).IsRequired();
            builder.Property(u=>u.DateOfBirth).IsRequired();
            builder.Property(u=>u.UserStatus).IsRequired();
        }
    }
}
