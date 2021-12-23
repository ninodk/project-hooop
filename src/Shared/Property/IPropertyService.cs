using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hooop.Shared.Property
{
    public interface IPropertyService
    {
        Task<PropertyResponse.GetIndex> GetIndexAsync(PropertyRequest.GetIndex request);
       // Task<PropertyResponse.GetDetail> GetDetailAsync(ArtworkRequest.GetDetail request);
        Task DeleteAsync(PropertyRequest.Delete request);
        Task<PropertyResponse.Create> CreateAsync(PropertyRequest.Create request);
        Task<PropertyResponse.Edit> EditAsync(PropertyRequest.Edit request);
    }
}
