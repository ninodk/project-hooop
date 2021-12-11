using Hooop.Domain.Gallery;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence
{
    public class ArtworkDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Artwork> Artwork { get; set; }
        public ArtworkDbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArtworkDbContext).Assembly);
        }
    }
}
