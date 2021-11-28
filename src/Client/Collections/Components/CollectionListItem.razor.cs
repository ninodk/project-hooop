using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;

namespace Hooop.Client.Collections.Components
{
    public partial class CollectionListItem
    {
        [Parameter] public CollectionDTO.Index Collection { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        private void NavigateToDetail()
        {
            NavigationManager.NavigateTo($"collections/{Collection.Id}");
        }
    }
}
