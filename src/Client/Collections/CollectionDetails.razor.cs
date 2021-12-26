using Append.Blazor.Sidepanel;
using Hooop.Client.Artwork;
using Hooop.Client.Collections.Components;
using Hooop.Shared.Artwork;
using Hooop.Shared.Collections;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hooop.Client.Collections
{
    public partial class CollectionDetails
    {
        private CollectionDTO.Detail collection;
        private List<ArtworkDTO.Index> artworks;
        public bool IsRequestingDelete { get; set; } = false;
        [Parameter] public int Id { get; set; }
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        [Inject] IArtworkService ArtworkService { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            CollectionRequest.GetDetail request = new() { CollectionId = Id };
            var response = await CollectionService.GetDetailAsync(request);
            collection = response.Collection;

            var responseArtworks = await ArtworkService.GetIndexByCollectieAsync(Id);
            artworks = responseArtworks.Artworks;
        }
        private void NavigateToCollections()
        {
            NavigationManager.NavigateTo($"collections");
        }
        private void NavigateToCreateArtwork()
        {
            NavigationManager.NavigateTo("kunstwerkOnlinePublicatie");
        }
        private void OpenEditForm()
        {
            var callback = EventCallback.Factory.Create(this, NavigateToCollections);
            var parameters = new Dictionary<string, object>
            {
                { nameof(Edit.CollectionId), collection.Id },
                { nameof(Edit.OnCollectionChanged), callback }
            };
            Sidepanel.Open<Edit>("Collectie", "Wijzigen", parameters);
        }
        private async Task DeleteCollectionAsync()
        {
            var request = new CollectionRequest.Delete
            {
                CollectionId = Id
            };
            await CollectionService.DeleteAsync(request);
            NavigateToCollections();
        }
        private void RequestDelete()
        {
            IsRequestingDelete = true;
        }
        private void CancelDeleteRequest()
        {
            IsRequestingDelete = false;
        }
    }
}
