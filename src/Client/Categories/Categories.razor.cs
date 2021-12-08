using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class Categories
    {
        [Inject] public ICategoryService CategoryService { get; set; }
        private List<CategoryDTO.Index> categories;

        protected override async Task OnInitializedAsync()
        {
            CategoryRequest.GetIndex request = new();
            var response = await CategoryService.GetIndexAsync(request);
            categories = response.Categories;
        }
    }
}
