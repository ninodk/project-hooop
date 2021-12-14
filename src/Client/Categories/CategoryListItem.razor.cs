using Append.Blazor.Sidepanel;
using Hooop.Shared.Categories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;

namespace Hooop.Client.Categories
{
    public partial class CategoryListItem
    {
        [Parameter] public CategoryDTO.Index Category { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        public bool CategoryOptions { get; set; } = false;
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
            CategoryOptions = !CategoryOptions;
        }
        
    }
}
