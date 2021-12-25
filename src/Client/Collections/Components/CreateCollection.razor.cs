using Append.Blazor.Sidepanel;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;

namespace Hooop.Client.Collections.Components
{
    public partial class CreateCollection
    {
        private IBrowserFile logoImage;
        public CollectionDTO.Create collection = new();
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnClickCallback { get; set; }
        [Inject] public StorageService StorageService { get; set; }
        private async Task CreateCollectionAsync()
        {
            CollectionRequest.Create request = new()
            {
                Collection = collection
            };
            var response = await CollectionService.CreateAsync(request);
            await StorageService.UploadImageAsync(response.UploadUriLogo, logoImage);
            //await OnClickCallback.InvokeAsync();
            
            NavigationManager.NavigateTo($"collections/{response.CollectionId}");
        }
        private void LoadImage(InputFileChangeEventArgs args)
        {
            logoImage = args.File;
            collection.LogoImage = logoImage.Name;
        }
    }
}
