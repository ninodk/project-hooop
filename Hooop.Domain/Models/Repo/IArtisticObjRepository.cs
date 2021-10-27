using System.Collections.Generic;

namespace Hooop.Domain.Repo
{
    public interface IArtisticObjRepository
    {
        ArtisticObj GetBy(int id);
        IEnumerable<ArtisticObj> GetAll();
        void Add(ArtisticObj artisticObj);
        void Delete(ArtisticObj artisticObj);
        void Update(ArtisticObj artisticObj);
        void SaveChanges();
    }
}