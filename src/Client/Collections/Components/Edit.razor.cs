using Append.Blazor.Sidepanel;
using Hooop.Client.Infrastructure;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Threading.Tasks;

namespace Hooop.Client.Collections.Components
{
    public partial class Edit
    {
        private CollectionDTO.Create collectionmodel = new();
        [Parameter] public int CollectionId { get; set; }
        [Parameter] public EventCallback OnCollectionChanged { get; set;}
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] public StorageService StorageService { get; set; }
        private IBrowserFile logoImage;
        private IBrowserFile featureImage;
        private IBrowserFile bannerImage;
        public bool logoImageChanged;
        public bool featureImageChanged;
        public bool bannerImageChanged;
        protected override async Task OnInitializedAsync()
        {
            CollectionDTO.Detail collection = new();
            var response = await CollectionService.GetDetailAsync(new CollectionRequest.GetDetail
            {
                CollectionId = CollectionId
            });
            collection = response.Collection;

            collectionmodel = new CollectionDTO.Create
            {
                Name = collection.Name,
                Description = collection.Description,
                LogoImage = collection.LogoImage,
                FeatureImage = collection.FeatureImage,
                BannerImage = collection.BannerImage,
                ExternalLink = collection.ExternalLink,
            };

        }
        private async Task EditCollectionAsync()
        {
            CollectionRequest.Edit request = new()
            {
                CollectionId = CollectionId,
                Collection = collectionmodel,
                LogoImageChanged = logoImageChanged,
                FeatureImageChanged = featureImageChanged,
                BannerImageChanged = bannerImageChanged,
            };
            var response = await CollectionService.EditAsync(request);
            if (logoImageChanged)
            {
                await StorageService.UploadImageAsync(response.UploadUriLogo, logoImage);
            }
            if (featureImageChanged)
            {
                await StorageService.UploadImageAsync(response.UploadUriFeature, featureImage);
            }
            if (bannerImageChanged)
            {
                await StorageService.UploadImageAsync(response.UploadUriBanner, bannerImage);
            }
            await OnCollectionChanged.InvokeAsync();
            Sidepanel.Close();
        }
        private void LoadLogoImage(InputFileChangeEventArgs args)
        {
            logoImageChanged = true;
            logoImage = args.File;
            collectionmodel.LogoImage = logoImage.Name;
        }
        private void LoadFeatureImage(InputFileChangeEventArgs args)
        {
            featureImageChanged = true;
            featureImage = args.File;
            collectionmodel.FeatureImage = featureImage.Name;
        }
        private void LoadBannerImage(InputFileChangeEventArgs args)
        {
            bannerImageChanged = true;
            bannerImage = args.File;
            collectionmodel.BannerImage = bannerImage.Name;

        }

    }
}
