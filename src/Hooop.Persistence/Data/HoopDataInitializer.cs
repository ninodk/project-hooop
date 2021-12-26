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
            //_dbContext.Database.EnsureDeleted();
            if (_dbContext.Database.EnsureCreated())
            {
                //SeedCategorie();
            }
        }

        private void SeedCategorie()
        {
            _dbContext.Categories.Add(new Category("Categorie","Categorie desc", "Fake image"));
            _dbContext.SaveChanges();
        }

        }

    }

