using Hooop.Shared.Artwork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Services
{
    public class ArtworkService : IArtworkService
    {
        public Task<ArtworkDTO.Detail> GetDetailAsync(int productId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ArtworkDTO.Index>> GetIndexAsync()
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int artworkId)
        {
            throw new NotImplementedException();
        }
    }
}
