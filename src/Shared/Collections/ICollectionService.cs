using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public interface ICollectionService
    {
        //Task<IEnumerable<CollectionDTO.Index>> GetIndexAsync();
        //Task<CollectionDTO.Detail> GetDetailAsync(int collectionID);
        Task<CollectionResponse.GetIndex> GetIndexAsync(CollectionRequest.GetIndex request);
        Task<CollectionResponse.GetDetail> GetDetailAsync(CollectionRequest.GetDetail request);
        Task<CollectionResponse.Create> CreateAsync(CollectionRequest.Create request);
        Task<CollectionResponse.GetList> GetListAsync();
        Task DeleteAsync(CollectionRequest.Delete request);
        Task<CollectionResponse.Edit> EditAsync(CollectionRequest.Edit request);
    }
}