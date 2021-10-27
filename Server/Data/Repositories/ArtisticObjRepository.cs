using System.Collections.Generic;
using System.Linq;
using Hooop.Domain;
using Microsoft.EntityFrameworkCore;

namespace Hooop.Server.Data.Repositories
{
    public class ArtisticObjRepository : Domain.Repo.IArtisticObjRepository
    {
        private readonly HooopContext _context;
        private readonly DbSet<ArtisticObj> _artisticObjs;

        public ArtisticObjRepository(HooopContext dbContext)
        {
            _context = dbContext;
            _artisticObjs = dbContext.ArtisticObjs;

        }

        public IEnumerable<ArtisticObj> GetAll()
        {
            return _artisticObjs.ToList();
        }

        public ArtisticObj GetBy(int id)
        {
            return _artisticObjs.SingleOrDefault(r => r.Id == id);
        }

        public void Add(ArtisticObj artObj)
        {
            _artisticObjs.Add(artObj);
        }

        public void Update(ArtisticObj artObj)
        {
            _context.Update(artObj);
        }

        public void Delete(ArtisticObj artObj)
        {
            _artisticObjs.Remove(artObj);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

    }
}