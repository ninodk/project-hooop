using Hooop.Domain.Common;
using Hooop.Domain.Gallery;
using Hooop.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Persistence.Data
{
    public class HoopDataInitializer
    {
        private readonly ArtworkDbContext _dbContext;

        public HoopDataInitializer(ArtworkDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void SeedData()
        {
            _dbContext.Database.EnsureDeleted();
            if (_dbContext.Database.EnsureCreated())
            {
                SeedCategorie();
                SeedCollection();
            }
        }

        private void SeedCategorie()
        {
            _dbContext.Categories.Add(new Category("Categorie","Categorie desc", "Fake image"));
            _dbContext.SaveChanges();
        }

        private void SeedCollection()
        {
            var user = SeedUser();
            _dbContext.Collections.Add(new Collection("Naam","Desc","Logo","Feature", "Banner", "External", user));
            _dbContext.SaveChanges();
        }

        private Administrator SeedUser()
        {
            var user = new Administrator(
                new Username("Nino", "De Kerpel"),
                new Address("Affligem", "Kerkweg 23", "1790", "Vlaams-Brabant", "Belgium"),
                "nino.dekerpel@hooopgallery.com",
                "+32492983964",
                new DateTime(2000, 5, 3),
                UserStatus.Active
                ) { Id = 1};

            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
            return user;
        }

    }
}
