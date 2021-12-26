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
        private IBrowserFile featureImage;
        private IBrowserFile bannerImage;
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
            await StorageService.UploadImageAsync(response.UploadUriFeature, featureImage);
            await StorageService.UploadImageAsync(response.UploadUriBanner, bannerImage);
            await OnClickCallback.InvokeAsync();

            //NavigationManager.NavigateTo($"collections/{response.CollectionId}");
        }
        private void LoadLogoImage(InputFileChangeEventArgs args)
        {
            logoImage = args.File;
            collection.LogoImage = logoImage.Name;
        }
        private void LoadFeatureImage(InputFileChangeEventArgs args)
        {
            featureImage = args.File;
            collection.FeatureImage = featureImage.Name;
        }
        private void LoadBannerImage(InputFileChangeEventArgs args)
        {
            bannerImage = args.File;
            collection.BannerImage = bannerImage.Name;
        }
    }
}
