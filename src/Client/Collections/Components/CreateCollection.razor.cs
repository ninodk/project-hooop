using Append.Blazor.Sidepanel;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;

namespace Hooop.Client.Collections.Components
{
    public partial class CreateCollection
    {
        public CollectionDTO.Create collection = new();
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnClickCallback { get; set; }
        private async Task CreateCollectionAsync()
        {
            CollectionRequest.Create request = new()
            {
                Collection = collection
            };
            await OnClickCallback.InvokeAsync();
            var response = await CollectionService.CreateAsync(request);
            //NavigationManager.NavigateTo($"collections/{response.CollectionId}");
        }
    }
}
