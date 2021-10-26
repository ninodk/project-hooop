using Microsoft.EntityFrameworkCore;
using System;
using Hooop.Domain;

namespace Hooop.Server.Data
{
    public class HooopContext : DbContext
    {
        public HooopContext(DbContextOptions<HooopContext> options)
            :base(options)
        {
            
        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
         
        }

        public DbSet<User> Users { get; set; }
        public DbSet<ArtisticObj> ArtisticObjs { get; set; }
    }
}