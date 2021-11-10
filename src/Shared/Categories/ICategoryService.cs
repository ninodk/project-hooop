using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hooop.Shared.Categories
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDTO.Index>> GetIndexAsync();
        Task<CategoryDTO.Index> GetDetailAsync(string catergoryName);

    }
}
