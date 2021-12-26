using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Artwork
{
    public interface IArtworkService
    {
        Task<ArtworkResponse.GetIndex> GetIndexAsync(ArtworkRequest.GetIndex request);
        List<ArtworkDTO.IndexApp> GetIndexAppAsync();
        Task<ArtworkResponse.GetUitgelicht> GetUitgelichtAsync();
        Task<ArtworkResponse.GetIndex> GetLatestAsync();
        Task<ArtworkResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request);
        Task DeleteAsync(ArtworkRequest.Delete request);
        Task<ArtworkResponse.Create> CreateAsync(ArtworkRequest.Create request);
        Task<ArtworkResponse.Edit> EditAsync(ArtworkRequest.Edit request);
        Task<ArtworkResponse.GetUitgelicht> EditUitgelichtAsync(int artworkId);
        Task<ArtworkResponse.GetIndex> GetIndexByCategoryAsync(int id);
        Task<ArtworkResponse.GetIndex> GetIndexByCollectieAsync(int id);
        public void SendRegisteredArtworkEmail(string email, string origin, int artworkId, string artworkName);
        public void SendeditedArtworkEmail(string email, string origin, int artworkId, string artworkName);

    }
}