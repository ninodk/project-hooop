using Append.Blazor.Sidepanel;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class Categories
    {
        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        private List<CategoryDTO.Index> categories;
        protected override async Task OnInitializedAsync()
        {
            CategoryRequest.GetIndex request = new();
            var response = await CategoryService.GetIndexAsync(request);
            categories = response.Categories;
        }
        private void OpenCreateForm()
        {
            Sidepanel.Open<Create>("Categorie", "Toevoegen");
        }
        
    }
}
