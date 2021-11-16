using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public interface IArtworkService
    {
        Task<IEnumerable<ArtworkDTO.Index>> GetIndexAsync();
        //Task<ArtworkDTO.Detail> GetDetailAsync(int id);
        Task<ArtworkDTO.Create> CreateAsync(ArtworkRequest.Create request);
    }
}
