using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Shared.Categories
{
    public interface ICategoryService
    {
        Task<CategoryResponse.GetIndex> GetIndexAsync(CategoryRequest.GetIndex request);
        Task<CategoryResponse.GetDetail> GetDetailAsync(CategoryRequest.GetDetail request);
        Task<CategoryResponse.Create> CreateAsync(CategoryRequest.Create request);
        Task<CategoryResponse.Edit> EditAsync(CategoryRequest.Edit request);
        Task<CategoryResponse.Edit> EditImageAsync(CategoryRequest.Edit request);
        Task<CategoryResponse.GetList> GetListAsync();
        Task DeleteAsync(CategoryRequest.Delete request);

    }
}
