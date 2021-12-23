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
    public class EventConfiguration<T> : IEntityTypeConfiguration<T> where T : Event
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.ToTable(typeof(T).Name);
            builder.Property(e => e.EventType).IsRequired();
            builder.Property(e => e.Date).IsRequired();
            builder.HasOne(e => e.From).WithMany().IsRequired();
            builder.HasOne(e => e.Artwork).WithMany().IsRequired();

        }
    }
}
