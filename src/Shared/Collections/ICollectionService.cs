using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Collections
{
    public interface ICollectionService
    {
        Task<IEnumerable<CollectionDTO.Index>> GetIndexAsync();
        Task<CollectionDTO.Detail> GetDetailAsync(int collectionID);
    }
}
