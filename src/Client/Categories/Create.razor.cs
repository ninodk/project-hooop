using Append.Blazor.Sidepanel;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class Create
    {
        private CategoryDTO.Mutate category = new();
        private string image;

        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        private async Task CreateProductAsync()
        {
            CategoryRequest.Create request = new()
            {
                Category = category
            };
            var response = await CategoryService.CreateAsync(request);
            NavigationManager.NavigateTo($"adminpanel");
        }
    }
}
