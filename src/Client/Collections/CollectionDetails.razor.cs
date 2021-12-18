using Append.Blazor.Sidepanel;
using Hooop.Client.Collections.Components;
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
        [Parameter] public int Id { get; set; }
        [Inject] public ICollectionService CollectionService { get; set; }
        [Inject] public NavigationManager NavigationManager { get; set; }
        [Inject] public ISidepanelService Sidepanel { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            CollectionRequest.GetDetail request = new() { CollectionId = Id };
            var response = await CollectionService.GetDetailAsync(request);
            collection = response.Collection;
            Console.WriteLine(collection.Name);
        }
        private void NavigateToDetail()
        {
            NavigationManager.NavigateTo($"collections");
        }
        private void NavigateToCreateArtwork()
        {
            NavigationManager.NavigateTo("kunstwerkOnlinePublicatie");
        }
        private void OpenEditForm()
        {
            var callback = EventCallback.Factory.Create(this, NavigateToDetail);
            var parameters = new Dictionary<string, object>
            {
                { nameof(Edit.CollectionId), collection.Id },
                { nameof(Edit.OnCollectionChanged), callback }
            };
            Sidepanel.Open<Edit>("Collectie", "Wijzigen", parameters);
        }
    }
}
