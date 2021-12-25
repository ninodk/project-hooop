using Append.Blazor.Sidepanel;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class Edit
    {
        [Parameter] public int CategoryId { get; set; }
        [Parameter] public EventCallback OnCategoryChanged { get; set; }
        private CategoryDTO.Mutate model = new();
        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public StorageService StorageService { get; set; }
        private IBrowserFile image;

        protected override async Task OnInitializedAsync()
        {
            CategoryDTO.Detail category = new();
            Console.WriteLine("ID: " + CategoryId);
            var response = await CategoryService.GetDetailAsync(new CategoryRequest.GetDetail
            {
                CategoryId = CategoryId
            });
            category = response.Category;

            
            model = new CategoryDTO.Mutate
            {
                Name = category.Name,
                FeatureImage = category.FeatureImage,
                Description = category.Description,
            };
            
        }
        private async Task EditCategoryAsync()
        {
            CategoryRequest.Edit request = new()
            {
                CategoryId = CategoryId,
                Category = model
            };

            var response = await CategoryService.EditAsync(request);
            await StorageService.UploadImageAsync(response.UploadUri, image);

            await OnCategoryChanged.InvokeAsync();
            
            Sidepanel.Close();
        }

        private void LoadImage(InputFileChangeEventArgs args)
        {
            image = args.File;
            model.FeatureImage = image.Name;
        }
    }
}
