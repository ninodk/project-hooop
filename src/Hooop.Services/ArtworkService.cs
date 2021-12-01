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

        public Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int artworkId)
        {
            throw new NotImplementedException();
        }

        public Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request)
        {
            throw new NotImplementedException();
        }

        public Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request)
        {
            throw new NotImplementedException();
        }
    }
}
