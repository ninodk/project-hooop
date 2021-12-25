using Hooop.Domain.Gallery;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hooop.Persistence.Configurations.Auctions;
using Hooop.Persistence.Configurations.Gallery;
using Hooop.Domain.Users;
using Hooop.Domain.Events;
using Hooop.Domain.Events.Orders;
using Hooop.Domain.Auctions;

namespace Hooop.Persistence
{
    public class ArtworkDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Collection> Collections { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Uitgelicht> Uitgelicht { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Order> Orders { get; set; }

        public ArtworkDbContext(DbContextOptions<ArtworkDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArtworkDbContext).Assembly);
        }
    }
}
