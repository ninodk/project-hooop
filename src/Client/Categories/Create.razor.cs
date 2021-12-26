using Append.Blazor.Sidepanel;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class Create
    {
        private CategoryDTO.Mutate category = new();
        private IBrowserFile image;

        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public StorageService StorageService { get; set; }

        private void LoadImage(InputFileChangeEventArgs args)
        {
            image = args.File;
            category.FeatureImage = image.Name;
        }
        private async Task CreateProductAsync()
        {
            CategoryRequest.Create request = new()
            {
                Category = category
            };
            var response = await CategoryService.CreateAsync(request);

            await StorageService.UploadImageAsync(response.UploadUri, image);
            NavigationManager.NavigateTo($"adminpanel");
        }
    }
}
