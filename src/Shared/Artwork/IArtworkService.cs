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
        Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request);
        Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request);
    }
}
