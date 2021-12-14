using Append.Blazor.Sidepanel;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Categories
{
    public partial class CategoryListItem
    {
        [Parameter] public CategoryDTO.Index Category { get; set; }
        [Inject] public ICategoryService CategoryService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        private bool categoryOptions { get; set; } = false;
        private bool isRequestingDelete { get; set; } = false;
        private void NavigateToDetail()
        {
            NavigationManager.NavigateTo("categories", true);
        }
        private void OpenEditForm()
        {
            var callback = EventCallback.Factory.Create(this, Sidepanel.Close);
            var parameters = new Dictionary<string, object>
            {
                { nameof(Edit.CategoryId), Category.Id },
                { nameof(Edit.OnCategoryChanged), callback }
            };
            Sidepanel.Open<Edit>("Category", "Wijzigen", parameters);
        }
        private void Toggle()
        {
            categoryOptions = !categoryOptions;
        }
        private async Task DeleteCategoryAsync()
        {
            var request = new CategoryRequest.Delete
            {
                CategoryId = Category.Id,
            };
            await CategoryService.DeleteAsync(request);
            NavigationManager.NavigateTo("/");
        }
        private void RequestDelete()
        {
            isRequestingDelete = true;
        }
        private void CancelDeleteRequest()
        {
            isRequestingDelete = false;
        }
        
    }
}
