using Append.Blazor.Sidepanel;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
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

        protected override async Task OnInitializedAsync()
        {
            CollectionDTO.Detail collection;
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
                Collection = collectionmodel
            };
            await CollectionService.EditAsync(request);
            await OnCollectionChanged.InvokeAsync();
            Sidepanel.Close();
        }

    }
}
